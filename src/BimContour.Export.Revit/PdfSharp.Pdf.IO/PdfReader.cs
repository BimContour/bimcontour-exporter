using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Extensions.Logging;
using PdfSharp.Drawing;
using PdfSharp.Internal;
using PdfSharp.Logging;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.Internal;
using PdfSharp.Pdf.Security;

namespace PdfSharp.Pdf.IO;

internal sealed class PdfReader
{
	private PdfReaderOptions _options;

	private PdfDocument _document;

	private readonly ILogger _logger;

	private PdfReader(ILogger? logger, PdfReaderOptions? options)
	{
		_logger = logger ?? PdfSharpLogHost.PdfReadingLogger;
		_options = options ?? new PdfReaderOptions();
	}

	public static int TestPdfFile(string path)
	{
		FileStream fileStream = null;
		try
		{
			string path2 = XPdfForm.ExtractPageNumber(path, out var _);
			if (File.Exists(path2))
			{
				fileStream = new FileStream(path2, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				byte[] array = new byte[1024];
				fileStream.Read(array, 0, 1024);
				return GetPdfFileVersion(array);
			}
		}
		catch
		{
		}
		finally
		{
			try
			{
				fileStream?.Close();
			}
			catch
			{
			}
		}
		return 0;
	}

	public static int TestPdfFile(Stream stream)
	{
		long num = -1L;
		try
		{
			num = stream.Position;
			byte[] array = new byte[1024];
			stream.Read(array, 0, 1024);
			return GetPdfFileVersion(array);
		}
		catch
		{
		}
		finally
		{
			try
			{
				if (num != -1)
				{
					stream.Position = num;
				}
			}
			catch
			{
			}
		}
		return 0;
	}

	public static int TestPdfFile(byte[] data)
	{
		return GetPdfFileVersion(data);
	}

	internal static int GetPdfFileVersion(byte[] bytes)
	{
		try
		{
			string text = PdfEncoders.RawEncoding.GetString(bytes, 0, bytes.Length);
			if (text[0] == '%' || text.Contains("%PDF"))
			{
				int num = text.IndexOf("PDF-", StringComparison.Ordinal);
				if (num > 0 && text[num + 5] == '.')
				{
					char c = text[num + 4];
					char c2 = text[num + 6];
					if (char.IsDigit(c) && char.IsDigit(c2))
					{
						int num2 = (c - 48) * 10 + (c2 - 48);
						if (num2 >= 10 && num2 <= 20)
						{
							return num2;
						}
					}
				}
			}
		}
		catch
		{
		}
		return 0;
	}

	public static PdfDocument Open(string path, PdfDocumentOpenMode openMode, PdfReaderOptions? options = null)
	{
		return Open(path, null, openMode, null, options);
	}

	public static PdfDocument Open(string path, PdfDocumentOpenMode openMode, PdfPasswordProvider passwordProvider, PdfReaderOptions? options = null)
	{
		return Open(path, null, openMode, passwordProvider, options);
	}

	public static PdfDocument Open(string path, string password, PdfDocumentOpenMode openMode, PdfReaderOptions? options = null)
	{
		return Open(path, password, openMode, null, options);
	}

	public static PdfDocument Open(string path, string? password, PdfDocumentOpenMode openMode, PdfPasswordProvider? passwordProvider, PdfReaderOptions? options = null)
	{
		return new PdfReader(null, options).OpenFromFile(path, password, openMode, passwordProvider);
	}

	public static PdfDocument Open(string path, PdfReaderOptions? options = null)
	{
		return Open(path, null, PdfDocumentOpenMode.Modify, null, options);
	}

	public static PdfDocument Open(string path, string password, PdfReaderOptions? options = null)
	{
		return Open(path, password, PdfDocumentOpenMode.Modify, null, options);
	}

	public static PdfDocument Open(Stream stream)
	{
		return Open(stream, PdfDocumentOpenMode.Modify);
	}

	public static PdfDocument Open(Stream stream, PdfDocumentOpenMode openMode, PdfReaderOptions? options = null)
	{
		return Open(stream, null, openMode, null, options);
	}

	public static PdfDocument Open(Stream stream, PdfDocumentOpenMode openMode, PdfPasswordProvider passwordProvider, PdfReaderOptions? options = null)
	{
		return Open(stream, null, openMode, passwordProvider, options);
	}

	public static PdfDocument Open(Stream stream, string? password, PdfDocumentOpenMode openMode, PdfReaderOptions? options = null)
	{
		return Open(stream, password, openMode, null, options);
	}

	public static PdfDocument Open(Stream stream, string? password, PdfDocumentOpenMode openMode, PdfPasswordProvider? passwordProvider, PdfReaderOptions? options = null)
	{
		return new PdfReader(null, options).OpenFromStream(stream, password, openMode, passwordProvider);
	}

	private PdfDocument OpenFromFile(string path, string? password, PdfDocumentOpenMode openMode, PdfPasswordProvider? passwordProvider)
	{
		PdfDocument pdfDocument;
		try
		{
			using Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
			pdfDocument = OpenFromStream(stream, password, openMode, passwordProvider);
			if (pdfDocument != null)
			{
				pdfDocument.FullPath = Path.GetFullPath(path);
			}
		}
		catch (Exception exception)
		{
			PdfSharpLogHost.Logger.LogError(exception, "Open a PDF document failed.");
			throw;
		}
		return pdfDocument;
	}

	private PdfDocument OpenFromStream(Stream stream, string? password, PdfDocumentOpenMode openMode, PdfPasswordProvider? passwordProvider, PdfReaderOptions? options = null)
	{
		try
		{
			Lexer lexer = new Lexer(stream, _logger);
			_document = new PdfDocument(lexer);
			_document._state |= DocumentState.Imported;
			_document._openMode = openMode;
			_document._fileSize = stream.Length;
			byte[] array = new byte[1024];
			stream.Position = 0L;
			stream.Read(array, 0, 1024);
			_document._version = GetPdfFileVersion(array);
			if (_document._version == 0)
			{
				throw new InvalidOperationException(PSSR.InvalidPdf);
			}
			_document.IrefTable.IsUnderConstruction = true;
			Parser parser = new Parser(_document, options ?? new PdfReaderOptions(), _logger);
			_document.Trailer = parser.ReadTrailer();
			if (_document.Trailer == null)
			{
				ParserDiagnostics.ThrowParserException("Invalid PDF file: no trailer found.");
			}
			if (_document.Trailer.Elements["/Encrypt"] is PdfReference pdfReference)
			{
				PdfObject pdfObject = parser.ReadIndirectObject(pdfReference, null, withoutDecrypting: true);
				pdfObject.Reference = pdfReference;
				pdfReference.Value = pdfObject;
				_document.SecurityHandler.PrepareForReading();
			}
			PdfStandardSecurityHandler effectiveSecurityHandler = _document.EffectiveSecurityHandler;
			if (effectiveSecurityHandler != null)
			{
				while (true)
				{
					switch (effectiveSecurityHandler.ValidatePassword(password))
					{
					case PasswordValidity.Invalid:
						if (passwordProvider != null)
						{
							PdfPasswordProviderArgs pdfPasswordProviderArgs2 = new PdfPasswordProviderArgs();
							passwordProvider(pdfPasswordProviderArgs2);
							if (pdfPasswordProviderArgs2.Abort)
							{
								return null;
							}
							password = pdfPasswordProviderArgs2.Password;
							continue;
						}
						if (password == null)
						{
							throw new PdfReaderException(PSSR.PasswordRequired);
						}
						throw new PdfReaderException(PSSR.InvalidPassword);
					case PasswordValidity.UserPassword:
						if (openMode == PdfDocumentOpenMode.Modify)
						{
							if (passwordProvider != null)
							{
								PdfPasswordProviderArgs pdfPasswordProviderArgs = new PdfPasswordProviderArgs();
								passwordProvider(pdfPasswordProviderArgs);
								if (pdfPasswordProviderArgs.Abort)
								{
									return null;
								}
								password = pdfPasswordProviderArgs.Password;
								continue;
							}
							throw new PdfReaderException(PSSR.OwnerPasswordRequired);
						}
						break;
					}
					break;
				}
			}
			else if (password != null)
			{
				PdfSharpLogHost.Logger.LogWarning("Password specified but document is not encrypted.");
			}
			parser.ReadAllObjectStreamsAndTheirReferences();
			parser.ReadAllIndirectObjects();
			effectiveSecurityHandler?.SetEncryptionToNoneAndResetPasswords();
			FinishReferences();
			RereadUnicodeStrings();
			if (openMode == PdfDocumentOpenMode.Modify)
			{
				if (_document.Internals.SecondDocumentID == "")
				{
					_document.Trailer.CreateNewDocumentIDs();
				}
				else
				{
					byte[] array2 = Guid.NewGuid().ToByteArray();
					_document.Internals.SecondDocumentID = PdfEncoders.RawEncoding.GetString(array2, 0, array2.Length);
				}
				_document.Info.ModificationDate = DateTime.Now;
				int num = _document.IrefTable.Compact();
				if (num != 0)
				{
					PdfSharpLogHost.PdfReadingLogger.LogInformation("Number of deleted unreachable objects: " + num);
				}
				_ = _document.Pages;
				_document.IrefTable.Renumber();
			}
		}
		catch (Exception exception)
		{
			_logger.LogError(exception, "Reading PDF document failed.");
			throw;
		}
		return _document;
	}

	private void FinishReferences()
	{
		HashSet<PdfObject> finishedObjects = new HashSet<PdfObject>();
		PdfReference[] allReferences = _document.IrefTable.AllReferences;
		foreach (PdfReference pdfReference in allReferences)
		{
			FinishItemReferences(pdfReference.Value, _document, finishedObjects);
		}
		_document.IrefTable.IsUnderConstruction = false;
		_document.Trailer.Finish();
	}

	private void FinishItemReferences(PdfItem? pdfItem, PdfDocument document, HashSet<PdfObject> finishedObjects)
	{
		if (!(pdfItem is PdfObject pdfObject) || !finishedObjects.Add(pdfObject))
		{
			return;
		}
		if (!(pdfObject is PdfDictionary dictionary))
		{
			if (pdfObject is PdfArray array)
			{
				FinishChildReferences(array, finishedObjects);
			}
		}
		else
		{
			FinishChildReferences(dictionary, finishedObjects);
		}
	}

	private void FinishChildReferences(PdfDictionary dictionary, HashSet<PdfObject> finishedObjects)
	{
		foreach (string key in dictionary.Elements.Keys)
		{
			PdfItem pdfItem = dictionary.Elements[key];
			if (pdfItem is PdfReference currentReference)
			{
				if (FinishReference(currentReference, out PdfItem actualReference, out PdfItem value))
				{
					dictionary.Elements[key] = actualReference;
				}
				pdfItem = value;
			}
			FinishItemReferences(pdfItem, _document, finishedObjects);
		}
	}

	private void FinishChildReferences(PdfArray array, HashSet<PdfObject> finishedObjects)
	{
		PdfArray.ArrayElements elements = array.Elements;
		for (int i = 0; i < elements.Count; i++)
		{
			PdfItem pdfItem = elements[i];
			if (pdfItem is PdfReference currentReference)
			{
				if (FinishReference(currentReference, out PdfItem actualReference, out PdfItem value))
				{
					elements[i] = actualReference;
				}
				pdfItem = value;
			}
			FinishItemReferences(pdfItem, _document, finishedObjects);
		}
	}

	private bool FinishReference(PdfReference currentReference, out PdfItem actualReference, out PdfItem value)
	{
		bool flag = false;
		PdfItem pdfItem = currentReference;
		if (pdfItem is PdfReference { Value: null })
		{
			pdfItem = _document.IrefTable[currentReference.ObjectID];
			flag = true;
		}
		if (pdfItem is PdfReference { Value: null })
		{
			pdfItem = PdfNull.Value;
			flag = true;
		}
		if (pdfItem == null)
		{
			pdfItem = PdfNull.Value;
			flag = true;
		}
		actualReference = pdfItem;
		if (!flag)
		{
			value = currentReference.Value;
		}
		else if (actualReference is PdfReference pdfReference3)
		{
			value = pdfReference3.Value;
		}
		else
		{
			value = PdfNull.Value;
		}
		return flag;
	}

	private void RereadUnicodeStrings()
	{
		foreach (PdfReference value in _document.IrefTable.ObjectTable.Values)
		{
			RereadUnicodeStrings(value.Value);
		}
	}

	private static void RereadUnicodeStrings(PdfItem pdfItem)
	{
		if (!(pdfItem is PdfArray pdfArray))
		{
			if (!(pdfItem is PdfDictionary { Elements: var elements }))
			{
				if (!(pdfItem is PdfString pdfString))
				{
					if (pdfItem is PdfStringObject pdfStringObject)
					{
						pdfStringObject.TryRereadAsUnicode();
					}
				}
				else
				{
					pdfString.TryRereadAsUnicode();
				}
				return;
			}
			{
				foreach (PdfItem item in elements.Select((KeyValuePair<string, PdfItem> x) => x.Value))
				{
					RereadUnicodeStrings(item);
				}
				return;
			}
		}
		foreach (PdfItem element in pdfArray.Elements)
		{
			RereadUnicodeStrings(element);
		}
	}
}
