using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Dtos.Analysis;
using BimContour.Export.Revit.Dtos.Models;
using BimContour.Export.Revit.Dtos.Projects;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.Models.AnalysisTree.Models;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils.Mvvm;
using NLog;
using Newtonsoft.Json;
using SevenZip.Compression.LZMA;

namespace BimContour.Export.Revit.ViewModels;

public class SelectAnalysisResultViewModel : ViewModelBase
{
	private readonly Window _window;

	private ILogger _logger;

	private ProjectDto _selectedProject;

	private BaseModel _selectedModel;

	private ObservableCollection<BaseModel> _availableModels = new ObservableCollection<BaseModel>();

	private BtcAnalysisResultDto _selectedAnalys;

	private ObservableCollection<BtcAnalysisResultDto> _availibleAnalysis = new ObservableCollection<BtcAnalysisResultDto>();

	private List<BtcAnalysisResultDto> _companyAnalyses = new List<BtcAnalysisResultDto>();

	private readonly BimContourCoreUrls _bimcontourUrls;

	private ObservableCollection<BimContourCoreModel> _bimcontourModels = new ObservableCollection<BimContourCoreModel>();

	private ObservableCollection<RevitModel> _revitModels = new ObservableCollection<RevitModel>();

	private ObservableCollection<ModelMapping> _modelNameMappings = new ObservableCollection<ModelMapping>();

	public static SelectAnalysisResultViewModel Instance { get; private set; }

	public List<ProjectDto> AvailableProjects { get; private set; }

	public ProjectDto SelectedProject
	{
		get
		{
			return _selectedProject;
		}
		set
		{
			_selectedProject = value;
			AvailableModels.Clear();
			if (_selectedProject.AllModels.Count != 0)
			{
				foreach (BaseModel allModel in _selectedProject.AllModels)
				{
					AvailableModels.Add(allModel);
				}
			}
			SelectedAnalysis = null;
			OnPropertyChanged("SelectedProject");
		}
	}

	public ObservableCollection<BaseModel> AvailableModels
	{
		get
		{
			return _availableModels;
		}
		set
		{
			_availableModels = value;
			OnPropertyChanged("AvailableModels");
		}
	}

	public BaseModel SelectedModel
	{
		get
		{
			return _selectedModel;
		}
		set
		{
			_selectedModel = value;
			if (_selectedModel != null)
			{
				AvailableAnalysis = _selectedModel.AnalysisResults;
			}
			if (AvailableAnalysis.Count != 0)
			{
				SelectedAnalysis = AvailableAnalysis.Last();
			}
			OnPropertyChanged("SelectedModel");
		}
	}

	public ObservableCollection<BtcAnalysisResultDto> AvailableAnalysis
	{
		get
		{
			return _availibleAnalysis;
		}
		set
		{
			_availibleAnalysis = value;
			OnPropertyChanged("AvailableAnalysis");
		}
	}

	public BtcAnalysisResultDto SelectedAnalysis
	{
		get
		{
			return _selectedAnalys;
		}
		set
		{
			_selectedAnalys = value;
			if (_selectedAnalys != null)
			{
				BimContourCoreModels = GetBimContourCoreModels();
				ModelMappings = InitModelMappings();
				OnPropertyChanged("ModelMappings");
				OnPropertyChanged("BimContourCoreModels");
			}
			OnPropertyChanged("SelectedAnalysis");
		}
	}

	public ObservableCollection<BimContourCoreModel> BimContourCoreModels
	{
		get
		{
			return _bimcontourModels;
		}
		set
		{
			_bimcontourModels = value;
			OnPropertyChanged("BimContourCoreModels");
		}
	}

	public ObservableCollection<RevitModel> RevitModels
	{
		get
		{
			return _revitModels;
		}
		set
		{
			_revitModels = value;
			OnPropertyChanged("RevitModels");
		}
	}

	public ObservableCollection<ModelMapping> ModelMappings
	{
		get
		{
			return _modelNameMappings;
		}
		set
		{
			_modelNameMappings = value;
			OnPropertyChanged("ModelMappings");
		}
	}

	public ICommand OkCommand => new RelayCommand((object o) =>
	{
		if (SelectedAnalysis == null || SelectedModel == null || SelectedProject == null)
		{
			MessageBox.Show((LocalizationManager.Instance.Localize("SelectAnAnalysisToContinue") as string) ?? "");
		}
		else
		{
			ReadSelectedAnalysisResult();
			_window.DialogResult = true;
			_window.Close();
		}
	});

	public ICommand CancelCommand => new RelayCommand((object o) =>
	{
		_window.Close();
	});

	public SelectAnalysisResultViewModel(Window window, string docTitle, Document document)
	{
		_logger = LogManager.LogFactory.GetCurrentClassLogger();
		RevitModels = new ObservableCollection<RevitModel>(GetRevitModels(document));
		_window = window;
		Instance = this;
		AvailableProjects = AuthManager.Instance.Projects;
		foreach (ProjectDto availableProject in AvailableProjects)
		{
			BaseModel baseModel = availableProject.AllModels.Where((BaseModel x) => x.Name == docTitle).FirstOrDefault();
			if (baseModel != null)
			{
				SelectedProject = availableProject;
				SelectedModel = baseModel;
				SelectedAnalysis = baseModel.AnalysisResults.Last();
				break;
			}
		}
		_bimcontourUrls = BimContourCoreUrls.Instance;
		_companyAnalyses = AuthManager.Instance.GetAnalysis();
	}

	private List<RevitModel> GetRevitModels(Document document)
	{
		List<RevitModel> list = new List<RevitModel>
		{
			new RevitModel(document.Title)
		};
		foreach (RevitLinkInstance item in (from RevitLinkInstance link in new FilteredElementCollector(document).OfClass(typeof(RevitLinkInstance))
			where link.GetLinkDocument() != null
			select link).ToList())
		{
			string personalName = ((Element)item).get_Parameter(BuiltInParameter.RVT_LINK_INSTANCE_NAME).AsString();
			string linkTypeName = ((Element)item).get_Parameter(BuiltInParameter.ELEM_TYPE_PARAM).AsValueString();
			list.Add(new RevitModel(personalName, linkTypeName));
		}
		return list;
	}

	private ObservableCollection<ModelMapping> InitModelMappings()
	{
		ObservableCollection<ModelMapping> observableCollection = new ObservableCollection<ModelMapping>();
		if (BimContourCoreModels.Count > 1)
		{
			foreach (RevitModel revitModel in RevitModels)
			{
				observableCollection.Add(new ModelMapping
				{
					BimContourCoreModel = (BimContourCoreModels.FirstOrDefault((BimContourCoreModel bimcontourModel) => revitModel.DisplayName.Contains(bimcontourModel.Name)) ?? BimContourCoreModels.First((BimContourCoreModel bimcontourModel) => bimcontourModel.Name == BimContourCoreModel.TITLE_IF_MODEL_NOT_SELECTED)),
					RevitModel = revitModel
				});
			}
		}
		return observableCollection;
	}

	private ObservableCollection<BimContourCoreModel> GetBimContourCoreModels()
	{
		List<BimContourCoreModel> list = new List<BimContourCoreModel>();
		int num = 0;
		if (!SelectedAnalysis.ChildAnalyzes.IsNullOrEmpty())
		{
			foreach (Guid childAnalysisGuid in SelectedAnalysis.ChildAnalyzes)
			{
				if (childAnalysisGuid != Guid.Empty)
				{
					BtcAnalysisResultDto chldAnalysis = _companyAnalyses.First((BtcAnalysisResultDto a) => a.Id == childAnalysisGuid);
					BaseModel baseModel = AvailableModels.First((BaseModel m) => m.Id == chldAnalysis.ModelId);
					list.Add(new BimContourCoreModel(baseModel.Name, num));
					num++;
				}
			}
		}
		list.Add(new BimContourCoreModel());
		return new ObservableCollection<BimContourCoreModel>(list);
	}

	public void ReadSelectedAnalysisResult()
	{
		string text = null;
		string text2 = null;
		try
		{
			using HttpClient httpClient = new HttpClient();
			AuthManager.Instance.SetAuthorization(httpClient);
			HttpResponseMessage result = httpClient.GetAsync($"{_bimcontourUrls.GetProjectControlServer()}/api/app/analysis/{SelectedAnalysis.Id}/treesAsStream").GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				throw new Exception($"Ошибка при получении данных: {result.StatusCode}");
			}
			byte[] result2 = result.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
			text = Path.GetTempFileName();
			File.WriteAllBytes(text, result2);
			text2 = Path.GetTempFileName();
			using (FileStream inStream = File.OpenRead(text))
			{
				using FileStream outStream = File.Create(text2);
				SevenZipDecompress(inStream, outStream);
			}
			using FileStream stream = File.OpenRead(text2);
			using StreamReader reader = new StreamReader(stream, Encoding.UTF8);
			using JsonTextReader reader2 = new JsonTextReader(reader);
			ResultTreesDto resultTreesDto = new JsonSerializer().Deserialize<ResultTreesDto>(reader2);
			SelectedAnalysis.Trees = resultTreesDto;
			SelectedAnalysis.Categoties = resultTreesDto.ElementsResultsTree[0].CategoryGroups;
		}
		catch (Exception ex)
		{
			_logger.Error("Read, decompress analys tree error: " + ex.Message + " " + ex.StackTrace);
		}
		finally
		{
			try
			{
				if (text != null && File.Exists(text))
				{
					File.Delete(text);
				}
				if (text2 != null && File.Exists(text2))
				{
					File.Delete(text2);
				}
			}
			catch (Exception ex2)
			{
				_logger.Error("Delete temp files error: " + ex2.Message + " " + ex2.StackTrace);
			}
		}
	}

	private void SevenZipDecompress(Stream inStream, Stream outStream)
	{
		inStream.Position = 0L;
		SevenZip.Compression.LZMA.Decoder decoder = new SevenZip.Compression.LZMA.Decoder();
		inStream.Seek(0L, SeekOrigin.Begin);
		byte[] array = new byte[5];
		if (inStream.Read(array, 0, 5) != 5)
		{
			throw new Exception("input .lzma is too short");
		}
		long num = 0L;
		for (int i = 0; i < 8; i++)
		{
			int num2 = inStream.ReadByte();
			if (num2 < 0)
			{
				throw new Exception("Can't Read 1");
			}
			num |= (long)((ulong)(byte)num2 << 8 * i);
		}
		decoder.SetDecoderProperties(array);
		long inSize = inStream.Length - inStream.Position;
		decoder.Code(inStream, outStream, inSize, num, null);
	}
}
