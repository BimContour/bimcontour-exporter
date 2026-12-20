using System;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using NLog;

namespace BimContour.Export.Revit.Utils.ExportPdf;

internal sealed class LinkedDocumentPrintScope : IDisposable
{
	private sealed class DiscardSharedCoordinatesSaveCallback : ISaveSharedCoordinatesCallback
	{
		public SaveModifiedLinksOptions GetSaveModifiedLinksOption(RevitLinkType linkType)
		{
			return SaveModifiedLinksOptions.DoNotSaveLinks;
		}
	}

	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	private static readonly ISaveSharedCoordinatesCallback DiscardSharedCoordinatesCallback = new DiscardSharedCoordinatesSaveCallback();

	private readonly Document _hostDoc;

	private readonly RevitLinkType _linkType;

	private readonly ModelPath _modelPath;

	private readonly string _modelPathForComparison;

	private Document _openedDocument;

	private bool _linkWasUnloaded;

	private bool _disposed;

	private LinkedDocumentPrintScope(Document hostDoc, RevitLinkType linkType, ModelPath modelPath, string modelPathForComparison)
	{
		_hostDoc = hostDoc;
		_linkType = linkType;
		_modelPath = modelPath;
		_modelPathForComparison = modelPathForComparison;
	}

	public static bool TryCreate(Document hostDoc, Document linkedDoc, out LinkedDocumentPrintScope scope, out string errorMessage)
	{
		scope = null;
		errorMessage = null;
		if (hostDoc == null || linkedDoc == null)
		{
			errorMessage = "Документ хоста или связи не задан.";
			return false;
		}
		if (!TryFindLinkType(hostDoc, linkedDoc, out var linkType, out errorMessage))
		{
			return false;
		}
		ModelPath absolutePath;
		string modelPathForComparison;
		try
		{
			absolutePath = linkType.GetExternalFileReference().GetAbsolutePath();
			modelPathForComparison = NormalizePath(ModelPathUtils.ConvertModelPathToUserVisiblePath(absolutePath));
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			return false;
		}
		scope = new LinkedDocumentPrintScope(hostDoc, linkType, absolutePath, modelPathForComparison);
		return true;
	}

	public bool TryOpen(out Document openedDocument, out string errorMessage)
	{
		openedDocument = null;
		errorMessage = null;
		try
		{
			if (RevitLinkType.IsLoaded(_hostDoc, _linkType.Id))
			{
				_linkType.Unload(DiscardSharedCoordinatesCallback);
				_linkWasUnloaded = true;
			}
			_openedDocument = _hostDoc.Application.OpenDocumentFile(_modelPath, new OpenOptions
			{
				AllowOpeningLocalByWrongUser = true
			});
			openedDocument = _openedDocument;
			return true;
		}
		catch (Exception ex)
		{
			errorMessage = ex.Message;
			CloseOpenedDocument();
			TryReloadLink();
			return false;
		}
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_disposed = true;
			CloseOpenedDocument();
			TryReloadLink();
		}
	}

	private void CloseOpenedDocument()
	{
		try
		{
			if (_openedDocument != null && _openedDocument.IsValidObject)
			{
				_openedDocument.Close(saveModified: false);
			}
		}
		catch (Exception exception)
		{
			Logger.Warn(exception, "[PDF_PRINT] Не удалось закрыть открытый файл связи по ссылке.");
		}
		_openedDocument = null;
		if (string.IsNullOrWhiteSpace(_modelPathForComparison))
		{
			return;
		}
		try
		{
			foreach (Document document in _hostDoc.Application.Documents)
			{
				if (document != null && document.IsValidObject && document != _hostDoc && TryGetDocumentPath(document, out var normalizedPath) && string.Equals(normalizedPath, _modelPathForComparison, StringComparison.OrdinalIgnoreCase))
				{
					document.Close(saveModified: false);
					Logger.Info("[PDF_PRINT] Закрыт фоновый экземпляр файла связи «{0}».", _modelPathForComparison);
					break;
				}
			}
		}
		catch (Exception exception2)
		{
			Logger.Warn(exception2, "[PDF_PRINT] Не удалось найти и закрыть фоновый экземпляр файла связи.");
		}
	}

	private void TryReloadLink()
	{
		if (!_linkWasUnloaded)
		{
			return;
		}
		try
		{
			if (_linkType.IsValidObject && !RevitLinkType.IsLoaded(_hostDoc, _linkType.Id))
			{
				_linkType.Load();
			}
		}
		catch (Exception exception)
		{
			Logger.Error(exception, "[PDF_PRINT] Не удалось загрузить связь «{0}» обратно в хост.", _linkType.Name);
		}
		_linkWasUnloaded = false;
	}

	private static bool TryGetDocumentPath(Document document, out string normalizedPath)
	{
		normalizedPath = null;
		try
		{
			if (string.IsNullOrWhiteSpace(document.PathName))
			{
				return false;
			}
			normalizedPath = NormalizePath(document.PathName);
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static string NormalizePath(string path)
	{
		if (!string.IsNullOrWhiteSpace(path))
		{
			return Path.GetFullPath(path);
		}
		return path;
	}

	private static bool TryFindLinkType(Document hostDoc, Document linkedDoc, out RevitLinkType linkType, out string errorMessage)
	{
		linkType = null;
		errorMessage = null;
		foreach (RevitLinkInstance item in new FilteredElementCollector(hostDoc).OfClass(typeof(RevitLinkInstance)).Cast<RevitLinkInstance>())
		{
			Document linkDocument = item.GetLinkDocument();
			if (linkDocument != null && (linkDocument == linkedDoc || string.Equals(linkDocument.Title, linkedDoc.Title, StringComparison.OrdinalIgnoreCase)) && hostDoc.GetElement(item.GetTypeId()) is RevitLinkType revitLinkType)
			{
				linkType = revitLinkType;
				return true;
			}
		}
		errorMessage = "Не найдена загруженная связь для документа «" + linkedDoc.Title + "».";
		return false;
	}
}
