using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using BimContour.Export.Domain.GeometryData;
using BimContour.Export.Domain.Metadata;
using BimContour.Export.Domain.Resources.Localization;
using BimContour.Export.Domain.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using BimContourCore.Storage.Shared;

namespace BimContour.Export.Domain.Services;

public class ExportManager
{
	private readonly IMetaModelFactory _modelFactory;

	private readonly IMetadataFactory _metadataFactory;

	private readonly IGeometryFactory _geometryFactory;

	private readonly IExportProgressManager _progressManager;

	private readonly IAuthorizationService _authorizationService;

	private readonly IStorageSerializer _storageSerializer;

	private readonly IStorageCompressor _storageCompressor;

	private string _urlModelsServer;

	private string _urlDataServer;

	private MetaModel _metaModel;

	public static Dictionary<string, List<int>> Dictionary = new Dictionary<string, List<int>>();

	public static ImmutableHashSet<int> InstancesLabels;

	public ExportManager(string modelsServer, string dataServer, IMetaModelFactory modelFactory, IMetadataFactory metadataFactory, IGeometryFactory geometryFactory, IExportProgressManager progressManager, IAuthorizationService authorizationService)
	{
		_modelFactory = modelFactory;
		_metadataFactory = metadataFactory;
		_geometryFactory = geometryFactory;
		_progressManager = progressManager;
		_authorizationService = authorizationService;
		_storageSerializer = new StorageSerializer();
		_storageCompressor = new LzmaStorageCompressor();
		_urlModelsServer = modelsServer + "/api/app";
		_urlDataServer = dataServer + "/api/app";
	}

	public void ProcessParallel()
	{
		_metaModel = new MetaModel();
		_metaModel.CompanyId = _authorizationService.GetCompanyId();
		_modelFactory.FetchMetamodelData(_metaModel);
		_metaModel.Levels = new List<MetaModelLevel>();
		_modelFactory.FetchLevelsData(_metaModel.Levels);
		_metaModel.MetaElements = new List<MetaElement>();
		if (_progressManager.IsCanceled)
		{
			return;
		}
		IList<object> list = _modelFactory.FetchElementsGuids();
		if (_progressManager.IsCanceled)
		{
			return;
		}
		_geometryFactory?.ExtractGeometryFromFile(list);
		IDictionary<int, object> dictionary = _metadataFactory.ConcurrentStorage.AddElements(list);
		int count = dictionary.Count;
		string text = $"revit-meta-{Guid.NewGuid():N}";
		string path = Path.Combine(Path.GetTempPath(), "BimContourCore", text);
		string path2 = Path.Combine(Path.GetTempPath(), "BimContourCore", "Model");
		string directoryName = Path.GetDirectoryName(path);
		string directoryName2 = Path.GetDirectoryName(path2);
		Directory.CreateDirectory(directoryName);
		Directory.CreateDirectory(directoryName2);
		if (_progressManager.IsCanceled)
		{
			return;
		}
		using (FileStream stream = new FileStream(path, FileMode.Create))
		{
			using StreamWriter textWriter = new StreamWriter(stream);
			using JsonTextWriter jsonTextWriter = new JsonTextWriter(textWriter);
			int location = -1;
			jsonTextWriter.WriteStartArray();
			_progressManager.Start(dictionary.Count, LocalizationStrings.ExtractingData, text);
			foreach (KeyValuePair<int, object> item in dictionary)
			{
				if (_progressManager.IsCanceled)
				{
					return;
				}
				int count2 = Interlocked.Increment(ref location);
				StringBuilder sb = new StringBuilder();
				StringWriter textWriter2 = new StringWriter(sb);
				using (JsonTextWriter jsonTextWriter2 = new JsonTextWriter(textWriter2))
				{
					if (_progressManager.IsActive)
					{
						_progressManager.Update(count2);
						jsonTextWriter2.WriteStartObject();
						_metadataFactory.FetchGeneralElementMetadata(item.Value, jsonTextWriter2, isRef: false);
						jsonTextWriter2.WritePropertyName("Meta");
						jsonTextWriter2.WriteStartObject();
						_metadataFactory.FetchInnerElementMetadata(item.Value, jsonTextWriter2, item.Key);
						jsonTextWriter2.WriteEndObject();
						jsonTextWriter2.WriteEndObject();
						_geometryFactory?.FetchElementGeometry(item.Value, item.Key);
						_metadataFactory.ConcurrentStorage.AddElementData(item.Key, item.Value, sb);
						continue;
					}
				}
				break;
			}
			List<KeyValuePair<object, StoredItem>> source = _metadataFactory.ConcurrentStorage.Elements.OrderBy((KeyValuePair<object, StoredItem> x) => x.Value.Index).ToList();
			List<StringBuilder> list2 = source.Select((KeyValuePair<object, StoredItem> x) => x.Value.Sb).ToList();
			for (int num = 0; num < list2.Count; num++)
			{
				jsonTextWriter.WriteRaw(list2[num].ToString());
				if (num != list2.Count - 1)
				{
					jsonTextWriter.WriteRaw(",");
				}
			}
			jsonTextWriter.WriteEndArray();
		}
		if (_progressManager.IsCanceled)
		{
			return;
		}
		_geometryFactory?.FetchInstancesGeometry();
		if (_progressManager.IsActive)
		{
			_progressManager.Reset(2, LocalizationStrings.PreparingData);
			_progressManager.Update(0);
			byte[] geometryData;
			using (FileStream stream2 = new FileStream(path, FileMode.Open, FileAccess.Read))
			{
				List<GeometryElementData> obj = _geometryFactory?.FinishAndGetGeometryData(list).OrderBy((KeyValuePair<int, GeometryElementData> x) => x.Key).Select((KeyValuePair<int, GeometryElementData> x) => x.Value)
					.ToList();
				geometryData = SerializeAndCompress(obj);
				_metaModel.MetaElementsZip = Compress(stream2);
			}
			File.Delete(path);
			_progressManager.Update(1);
			byte[] glb = _geometryFactory?.Finish();
			_metaModel.TotalElementsCount = count;
			_metaModel.ElementsCount = count;
			_metaModel.Glb = glb;
			_metaModel.GeometryData = geometryData;
			using FileStream stream3 = new FileStream(directoryName2 + "/" + _metaModel.Name + ".zip", FileMode.Create);
			using ZipArchive zipArchive = new ZipArchive(stream3, ZipArchiveMode.Create);
			ZipArchiveEntry zipArchiveEntry = zipArchive.CreateEntry("model");
			using (BinaryWriter binaryWriter = new BinaryWriter(zipArchiveEntry.Open()))
			{
				binaryWriter.Write(Encoding.UTF8.GetBytes(JObject.FromObject(_metaModel).ToString()));
			}
			ZipArchiveEntry zipArchiveEntry2 = zipArchive.CreateEntry("meta");
			using (BinaryWriter binaryWriter2 = new BinaryWriter(zipArchiveEntry2.Open()))
			{
				if (_metaModel.MetaElementsZip != null)
				{
					binaryWriter2.Write(_metaModel.MetaElementsZip);
				}
				else
				{
					binaryWriter2.Write(string.Empty.GetBytes());
				}
			}
			ZipArchiveEntry zipArchiveEntry3 = zipArchive.CreateEntry("glb");
			using (BinaryWriter binaryWriter3 = new BinaryWriter(zipArchiveEntry3.Open()))
			{
				if (_metaModel.Glb != null)
				{
					binaryWriter3.Write(_metaModel.Glb);
				}
				else
				{
					binaryWriter3.Write(string.Empty.GetBytes());
				}
			}
			ZipArchiveEntry zipArchiveEntry4 = zipArchive.CreateEntry("geom");
			using BinaryWriter binaryWriter4 = new BinaryWriter(zipArchiveEntry4.Open());
			if (_metaModel.GeometryData != null)
			{
				binaryWriter4.Write(_metaModel.GeometryData);
			}
			else
			{
				binaryWriter4.Write(string.Empty.GetBytes());
			}
		}
		if (_progressManager.IsCanceled)
		{
			return;
		}
		try
		{
			SendData();
		}
		catch (Exception value)
		{
			_progressManager.Stop();
			Console.WriteLine(value);
		}
		finally
		{
		}
	}

	private byte[] SerializeAndCompress<T>(T obj)
	{
		using MemoryStream memoryStream = new MemoryStream();
		_storageSerializer.SerializeAsync(obj, memoryStream).GetAwaiter().GetResult();
		using MemoryStream memoryStream2 = new MemoryStream();
		_storageCompressor.CompressAsync(memoryStream, memoryStream2);
		return memoryStream2.GetAllBytes();
	}

	private byte[] Compress(Stream stream)
	{
		using MemoryStream memoryStream = new MemoryStream();
		_storageCompressor.CompressAsync(stream, memoryStream);
		return memoryStream.GetAllBytes();
	}

	public void Process()
	{
		_metaModel = new MetaModel();
		_modelFactory.FetchMetamodelData(_metaModel);
		_metaModel.Levels = new List<MetaModelLevel>();
		_modelFactory.FetchLevelsData(_metaModel.Levels);
		_metaModel.MetaElements = new List<MetaElement>();
		IList<object> list = _modelFactory.FetchElementsGuids();
		int count = list.Count;
		_progressManager.Start(count, LocalizationStrings.ExtractingData, _metaModel.Name);
		StringBuilder stringBuilder = new StringBuilder();
		StringWriter textWriter = new StringWriter(stringBuilder);
		int num = 0;
		using (JsonTextWriter jsonTextWriter = new JsonTextWriter(textWriter))
		{
			jsonTextWriter.WriteStartArray();
			foreach (object item in list)
			{
				if (_progressManager.IsActive)
				{
					_progressManager.Update(num);
					jsonTextWriter.WriteStartObject();
					_metadataFactory.FetchGeneralElementMetadata(item, jsonTextWriter, isRef: true);
					jsonTextWriter.WritePropertyName("Meta");
					jsonTextWriter.WriteStartObject();
					_metadataFactory.FetchGeneralElementMetadata(item, jsonTextWriter, isRef: true);
					jsonTextWriter.WriteEndObject();
					jsonTextWriter.WritePropertyName("Meta");
					jsonTextWriter.WriteStartObject();
					_metadataFactory.FetchInnerElementMetadata(item, jsonTextWriter);
					jsonTextWriter.WriteEndObject();
					jsonTextWriter.WriteEndObject();
					_geometryFactory.FetchElementGeometry(item, num);
					num++;
					continue;
				}
				break;
			}
		}
		if (_progressManager.IsActive)
		{
			_progressManager.Reset(2, LocalizationStrings.PreparingData);
			_progressManager.Update(0);
			_metaModel.MetaElementsZip = Compression.CompressString(stringBuilder.ToString());
			_progressManager.Update(1);
			byte[] glb = _geometryFactory.Finish();
			_metaModel.TotalElementsCount = list.Count;
			_metaModel.ElementsCount = list.Count;
			_metaModel.Glb = glb;
		}
		if (_progressManager.IsCanceled)
		{
			return;
		}
		try
		{
			SendData();
		}
		catch (Exception value)
		{
			_progressManager.Stop();
			Console.WriteLine(value);
		}
		finally
		{
		}
	}

	private void SendData()
	{
		using HttpClient httpClient = _authorizationService.GetAuthorizedHttpClient();
		_authorizationService.SetAuthorization(httpClient);
		JObject jObject = JObject.FromObject(_metaModel);
		_progressManager.Reset(2, LocalizationStrings.Sending);
		string path = Path.Combine(Path.GetTempPath(), "BimContourCore", "Model");
		string directoryName = Path.GetDirectoryName(path);
		using FileStream content = File.OpenRead(directoryName + "/" + _metaModel.Name + ".zip");
		StreamContent streamContent = new StreamContent(content);
		streamContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
		_progressManager.Update(0);
		HttpResponseMessage result = httpClient.PostAsync(_urlModelsServer + "/metamodels/zip", streamContent).GetAwaiter().GetResult();
		if (result.IsSuccessStatusCode)
		{
			_progressManager.Update(1);
		}
	}
}
