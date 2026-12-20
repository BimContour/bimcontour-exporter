using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Windows;
using System.Windows.Input;
using BimContour.Export.Revit.Models.DataProjectTree;
using BimContour.Export.Revit.Models.Tree;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.Utils.Mvvm;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.ViewModels;

public class DataProjectViewModel : ViewModelBase
{
	private readonly Window _window;

	public DataProjectsTree Tree { get; set; }

	public DataProjectModel SelectedDataProject { get; private set; } = new DataProjectModel();

	public ICommand OkCommand => new RelayCommand((object parameter) =>
	{
		if (parameter is TreeList treeList && treeList.SelectedItems.Count > 0)
		{
			object tag = (treeList.SelectedItems[0] as TreeNode).Tag;
			if (tag is DataProject)
			{
				DataProject dataProject = tag as DataProject;
				SelectedDataProject.ProjectId = dataProject.Id;
			}
			else if (tag is Folder)
			{
				Folder folder = tag as Folder;
				SelectedDataProject.ProjectId = folder.ProjectId;
				SelectedDataProject.FolderId = folder.Id;
			}
			_window.DialogResult = true;
			_window.Close();
		}
	});

	public ICommand CancelCommand => new RelayCommand((object parameter) =>
	{
		_window.Close();
	});

	public DataProjectViewModel(Window window)
	{
		Tree = GetTree();
		OnPropertyChanged("Tree");
		_window = window;
	}

	private DataProjectsTree GetTree()
	{
		DataProjectsTree dataProjectsTree = new DataProjectsTree();
		foreach (DataProjectDto dataProject2 in GetDataProjects())
		{
			DataProject dataProject = new DataProject(dataProject2.Id, dataProject2.Name);
			foreach (FolderDto folder in dataProject2.Folders)
			{
				dataProject.Children.Add(GetFolder(folder, dataProject.Id));
			}
			dataProjectsTree.Root.Children.Add(dataProject);
		}
		return dataProjectsTree;
	}

	private List<DataProjectDto> GetDataProjects()
	{
		List<DataProjectDto> result = new List<DataProjectDto>();
		using HttpClient httpClient = new HttpClient();
		string requestUri = $"{BimContourCoreUrls.Instance.GetDataServer()}/api/app/data-project/{AuthManager.Instance.SelectedCompany.Id}";
		AuthManager.Instance.SetAuthorization(httpClient);
		try
		{
			result = JsonConvert.DeserializeObject<List<DataProjectDto>>(httpClient.GetStringAsync(requestUri).GetAwaiter().GetResult());
		}
		catch
		{
			MessageBox.Show("Не удалось получить проекты");
		}
		return result;
	}

	private Folder GetFolder(FolderDto f, Guid projectId)
	{
		Folder folder = new Folder(f.Id, projectId, f.Name);
		foreach (FolderDto folder2 in f.Folders)
		{
			folder.Children.Add(GetFolder(folder2, projectId));
		}
		return folder;
	}
}
