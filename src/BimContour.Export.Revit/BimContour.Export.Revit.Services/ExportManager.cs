using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BimContour.Export.Domain.Metadata;
using BimContour.Export.Domain.Services;
using BimContour.Export.Revit.Dtos;
using BimContour.Export.Revit.Models;
using BimContour.Export.Revit.Models.DataProjectTree;
using BimContour.Export.Revit.Models.Destinations;
using BimContour.Export.Revit.Resources;
using BimContour.Export.Revit.Services.Destinations;
using NLog;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using BimContourCore.Storage.Shared;

namespace BimContour.Export.Revit.Services;

public class ExportManager
{
	private readonly IMetaModelFactory _modelFactory;

	private readonly IMetadataFactory _metadataFactory;

	private readonly IGeometryFactory _geometryFactory;

	private readonly IExportProgressManager _progressManager;

	private readonly IAuthorizationService _authorizationService;

	private static readonly IStorageCompressor _storageCompressor = new LzmaStorageCompressor();

	private readonly string _urlModelsServer;

	private readonly string _urlDataServer;

	private MetaModel _metaModel;

	private readonly ILogger _logger;

	public double MetaDataFileSize { get; set; }

	public int? ParameterCount { get; set; } = 0;

	public string LastSavedModelPath { get; set; } = "";

	public Guid ModelVersionGuid { get; set; } = Guid.Empty;

	public Guid ModelGuid { get; set; } = Guid.Empty;

	public ExportManager(string modelsServer, string dataServer, IMetaModelFactory modelFactory, IMetadataFactory metadataFactory, IGeometryFactory geometryFactory, IExportProgressManager progressManager, IAuthorizationService authorizationService)
	{
		_modelFactory = modelFactory;
		_metadataFactory = metadataFactory;
		_geometryFactory = geometryFactory;
		_progressManager = progressManager;
		_authorizationService = authorizationService;
		_urlModelsServer = modelsServer + "/api/app";
		_urlDataServer = dataServer + "/api/app";
		_logger = LogManager.LogFactory.GetCurrentClassLogger();
	}

	public void Process(bool saveModelLocal, bool sendModel, DataProjectModel dataProject = null, string pathToSaveLocalModel = null, string modelName = null, ExportDestinationsSelection destinations = null)
	{
		if (AuthManager.Instance.SelectedCompany == null)
		{
			MessageBox.Show(Strings.CompanyNotSelected);
			return;
		}
		if (dataProject == null)
		{
			dataProject = new DataProjectModel();
		}
		if (destinations == null)
		{
			destinations = new ExportDestinationsSelection();
		}
		_metaModel = new MetaModel
		{
			CompanyId = _authorizationService.GetCompanyId(),
			DataProjectId = dataProject.ProjectId,
			DataProjectFolderId = dataProject.FolderId
		};
		_modelFactory.FetchMetamodelData(_metaModel);
		if (!string.IsNullOrEmpty(modelName))
		{
			_metaModel.Name = modelName;
		}
		_metaModel.Levels = new List<MetaModelLevel>();
		_modelFactory.FetchLevelsData(_metaModel.Levels);
		_metaModel.MetaElements = new List<MetaElement>();
		int totalElementsCount = _modelFactory.GetTotalElementsCount();
		IList<object> els = _modelFactory.FetchElementsGuids();
		els = _metadataFactory.StorageElements.AddElements(els).ToList();
		int count = els.Count;
		List<object> list = els.ToList();
		string path = $"revit-meta-{Guid.NewGuid():N}";
		string text = Path.Combine(Path.GetTempPath(), "BimContourCore", path);
		string directoryName = Path.GetDirectoryName(Path.Combine(Path.GetTempPath(), "BimContourCore", "Model"));
		string directoryName2 = Path.GetDirectoryName(text);
		Directory.CreateDirectory(directoryName);
		Directory.CreateDirectory(directoryName2);
		if (!string.IsNullOrEmpty(modelName) && AgentConnectionManager.Instance.IsOnline)
		{
			AgentConnectionManager.Instance.WorkerSendJobProgress(10);
		}
		using (FileStream stream = new FileStream(text, FileMode.Create))
		{
			using StreamWriter textWriter = new StreamWriter(stream);
			int num = 3;
			using (JsonTextWriter jsonTextWriter = new JsonTextWriter(textWriter))
			{
				jsonTextWriter.WriteStartArray();
				bool flag = false;
				for (int i = 1; i <= num; i++)
				{
					int num2 = 0;
					if (i == 3)
					{
						_metadataFactory.StorageElements.End = true;
					}
					if (i == 1)
					{
						_progressManager.Start(list.Count, Strings.ProgressStatusExporting, (!string.IsNullOrEmpty(modelName)) ? modelName : _metaModel.ModelPath);
					}
					else
					{
						_progressManager.Reset(list.Count, string.Format(Strings.ProgressStatusExportingRefs, i));
					}
					int num3 = 0;
					foreach (object item in list)
					{
						try
						{
							if (!_progressManager.IsActive)
							{
								break;
							}
							_progressManager.Update(num2);
							jsonTextWriter.WriteStartObject();
							_metadataFactory.FetchGeneralElementMetadata(item, jsonTextWriter, flag);
							jsonTextWriter.WritePropertyName("Meta");
							jsonTextWriter.WriteStartObject();
							_metadataFactory.FetchInnerElementMetadata(item, jsonTextWriter, -1, flag);
							jsonTextWriter.WriteEndObject();
							jsonTextWriter.WriteEndObject();
							if (!flag)
							{
								_geometryFactory.FetchElementGeometry(item, num2);
								_metaModel.ElementsCount++;
							}
							num2++;
							if ((double)num2 / (double)count * 100.0 >= (double)(num3 * 10))
							{
								if (!string.IsNullOrEmpty(modelName) && AgentConnectionManager.Instance.IsOnline)
								{
									AgentConnectionManager.Instance.WorkerSendJobProgress(num3 * 10);
								}
								num3++;
							}
							continue;
						}
						catch (Exception)
						{
							if (item is ExportElement exportElement)
							{
								MessageBox.Show($"{Strings.MetadataError}: {exportElement.Element.Name} - {exportElement.Element.Id}");
							}
							throw;
						}
					}
					list = _metadataFactory.StorageElements.ReferenceElements.Values.Select((StoredItem x) => x.Item).ToList();
					if (!list.Any())
					{
						break;
					}
					flag = true;
					_metadataFactory.StorageElements.AddElements(list);
					_metadataFactory.StorageElements.ReferenceElements.Clear();
				}
				jsonTextWriter.WriteEndArray();
			}
			ParameterCount = (_metadataFactory as MetadataFactory)?.ParameterCount;
		}
		_geometryFactory?.FetchInstancesGeometry();
		if (!string.IsNullOrEmpty(modelName) && AgentConnectionManager.Instance.IsOnline)
		{
			AgentConnectionManager.Instance.WorkerSendJobProgress(100);
		}
		string text2 = string.Empty;
		if (_progressManager.IsActive)
		{
			_progressManager.Reset(2, Strings.ProgressStatusSending);
			_progressManager.Update(0);
			string s = JsonConvert.SerializeObject(_geometryFactory?.GetGeometryData(els));
			using MemoryStream inStream = new MemoryStream(Encoding.UTF8.GetBytes(s));
			using MemoryStream memoryStream = new MemoryStream();
			_storageCompressor.CompressAsync(inStream, memoryStream).GetAwaiter().GetResult();
			byte[] allBytes = memoryStream.GetAllBytes();
			using FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read);
			using MemoryStream memoryStream2 = new MemoryStream();
			_storageCompressor.CompressAsync(fileStream, memoryStream2).GetAwaiter().GetResult();
			_metaModel.MetaElementsZip = memoryStream2.GetAllBytes();
			fileStream.Dispose();
			MetaDataFileSize = Math.Round((double)new FileInfo(text).Length / 1024.0, 0);
			File.Delete(text);
			_progressManager.Update(1);
			byte[] array = _geometryFactory.Finish();
			_metaModel.TotalElementsCount = totalElementsCount;
			_metaModel.ElementsCount = count;
			_metaModel.Glb = array;
			_metaModel.GeometryData = allBytes;
			text2 = GetPathToLocalZip(directoryName2, saveModelLocal, pathToSaveLocalModel);
			using (FileStream stream2 = new FileStream(text2, FileMode.Create))
			{
				using ZipArchive zipArchive = new ZipArchive(stream2, ZipArchiveMode.Create);
				ZipArchiveEntry zipArchiveEntry = zipArchive.CreateEntry("model");
				_logger.Info("Creating model sub-entry in the archive");
				using (BinaryWriter binaryWriter = new BinaryWriter(zipArchiveEntry.Open()))
				{
					binaryWriter.Write(Encoding.UTF8.GetBytes(JObject.FromObject(_metaModel).ToString()));
				}
				_logger.Info($"Creating meta sub-entry in the archive, size {_metaModel.MetaElementsZip.Length}");
				using (BinaryWriter binaryWriter2 = new BinaryWriter(zipArchive.CreateEntry("meta").Open()))
				{
					binaryWriter2.Write(_metaModel.MetaElementsZip);
				}
				_logger.Info($"Creating glb sub-entry in the archive, size {array.Length}");
				using (BinaryWriter binaryWriter3 = new BinaryWriter(zipArchive.CreateEntry("glb").Open()))
				{
					binaryWriter3.Write(_metaModel.Glb);
				}
				_logger.Info($"Creating additional geometry data sub-entry in the archive, size {allBytes.Length}");
				using BinaryWriter binaryWriter4 = new BinaryWriter(zipArchive.CreateEntry("geom").Open());
				binaryWriter4.Write(_metaModel.GeometryData);
			}
			LastSavedModelPath = text2;
		}
		if (_progressManager.IsCanceled)
		{
			return;
		}
		try
		{
			if (sendModel)
			{
				SendData(text2);
				AssociateWithBusinessProjects(destinations);
			}
		}
		catch (Exception ex2)
		{
			LogManager.SendExternalLog(ex2);
			MessageBox.Show("Ошибка при отправке модели: " + ex2.Message);
			return;
		}
		_logger.Info("Clear elements data...");
		_metadataFactory.StorageElements.Clear();
		_progressManager.Stop();
	}

	private void AssociateWithBusinessProjects(ExportDestinationsSelection destinations)
	{
		if (destinations != null && !(ModelGuid == Guid.Empty))
		{
			if (destinations.Value != null && !destinations.Value.IsEmpty)
			{
				ExportDestinationProjectService.TryAddModelToProject(BimContourCoreServiceKind.Value, destinations.Value, ModelGuid);
			}
			if (destinations.Control != null && !destinations.Control.IsEmpty)
			{
				ExportDestinationProjectService.TryAddModelToProject(BimContourCoreServiceKind.Control, destinations.Control, ModelGuid);
			}
		}
	}

	private string GetPathToLocalZip(string modelDir, bool saveModelLocal, string pathToSaveLocalModel)
	{
		if (saveModelLocal && !string.IsNullOrWhiteSpace(pathToSaveLocalModel) && Directory.Exists(pathToSaveLocalModel))
		{
			return Path.Combine(pathToSaveLocalModel, _metaModel.Name + ".zip");
		}
		return Path.Combine(modelDir, _metaModel.Name + ".zip");
	}

	private void SendData(string zipPath)
	{
		int num = ((!SettingsStorage.Instance.Export.AllowRetryModelSend) ? 1 : 3);
		Path.GetDirectoryName(Path.Combine(Path.GetTempPath(), "BimContourCore", "Model"));
		string text = _urlModelsServer + "/metamodels/zip";
		for (int i = 1; i <= num; i++)
		{
			try
			{
				if (!_progressManager.IsActive)
				{
					_logger.Warn("Send operation was cancelled by user.");
					break;
				}
				using HttpClient httpClient = new HttpClient();
				httpClient.Timeout = TimeSpan.FromMinutes(10.0);
				_authorizationService.SetAuthorization(httpClient);
				_progressManager.Reset(2, Strings.ProgressStatusSending);
				_logger.Info($"Reading the zip archive of the exported model, size: {new FileInfo(zipPath).Length}");
				using FileStream content = File.OpenRead(zipPath);
				using StreamContent streamContent = new StreamContent(content);
				streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
				_progressManager.Update(0);
				using HttpResponseMessage httpResponseMessage = httpClient.PostAsync(text, streamContent).GetAwaiter().GetResult();
				_logger.Info($"Received a response to url: {text}, code {httpResponseMessage.StatusCode}");
				string text2 = httpResponseMessage.Content?.ReadAsStringAsync().GetAwaiter().GetResult() ?? "";
				if (httpResponseMessage.IsSuccessStatusCode)
				{
					MetaModelCreateResponse metaModelCreateResponse = JsonConvert.DeserializeObject<MetaModelCreateResponse>(httpResponseMessage.Content.ReadAsStringAsync().GetAwaiter().GetResult());
					ModelVersionGuid = metaModelCreateResponse.MetaModelVersionId;
					ModelGuid = metaModelCreateResponse.MetaModelId;
					_progressManager.Update(1);
					break;
				}
				_logger.Warn($"Failed to send data. Server URL: {_urlModelsServer}, Response body: {text2}, (attempt {i}/{num}).");
				if (IsTransientError(httpResponseMessage.StatusCode))
				{
					WaitBeforeRetry(i);
					continue;
				}
				ShowError(httpResponseMessage.StatusCode, text2);
				break;
			}
			catch (HttpRequestException ex)
			{
				_logger.Warn($"HttpRequestException on attempt {i}: {ex.Message}");
				if (i < num)
				{
					WaitBeforeRetry(i);
					continue;
				}
				_logger.Error($"Giving up after {i} attempts: {ex.Message}");
				throw;
			}
			catch (TaskCanceledException ex2)
			{
				_logger.Warn($"Request timeout on attempt {i}: {ex2.Message}");
				if (i < num)
				{
					WaitBeforeRetry(i);
					continue;
				}
				_logger.Error($"Giving up after {i} attempts: {ex2.Message}");
				throw;
			}
		}
	}

	private void WaitBeforeRetry(int attempt)
	{
		int num = attempt * 10;
		_logger.Info($"Retrying after {num} seconds...");
		Thread.Sleep(num * 1000);
	}

	private bool IsTransientError(HttpStatusCode statusCode)
	{
		if (statusCode != HttpStatusCode.RequestTimeout)
		{
			return statusCode == (HttpStatusCode)429;
		}
		return true;
	}

	private void ShowError(HttpStatusCode status, string body)
	{
		string text = "Ошибка отправки модели:" + $"{Environment.NewLine}Код ошибки: {status} ({(int)status})" + Environment.NewLine + Environment.NewLine + "Сообщение ошибки:" + Environment.NewLine + body;
		_logger.Error(text);
		MessageBox.Show(text, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Hand);
	}

	public int GetTotalElementCount()
	{
		return _metaModel.TotalElementsCount;
	}

	public string GetModelId()
	{
		return _metaModel.Id.ToString();
	}
}
