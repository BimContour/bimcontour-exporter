using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Text;
using BimContour.Export.Revit.Dto.Folder;
using BimContour.Export.Revit.Dtos.Models;
using BimContour.Export.Revit.Dtos.Projects;
using BimContour.Export.Revit.Models.Destinations;
using NLog;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Services.Destinations;

public static class ExportDestinationProjectService
{
	private static readonly ILogger Logger = LogManager.LogFactory.GetCurrentClassLogger();

	public static ObservableCollection<DestinationTreeNode> LoadTree(BimContourCoreServiceKind service)
	{
		return service switch
		{
			BimContourCoreServiceKind.Value => LoadBusinessTree(BimContourCoreUrls.Instance.GetCompanyServer()), 
			BimContourCoreServiceKind.Control => LoadBusinessTree(BimContourCoreUrls.Instance.GetProjectControlServer()), 
			_ => new ObservableCollection<DestinationTreeNode>(), 
		};
	}

	public static ExportDestinationPath FindExistingPathByModelName(BimContourCoreServiceKind service, string modelName)
	{
		if (string.IsNullOrWhiteSpace(modelName))
		{
			return ExportDestinationPath.Empty;
		}
		return FindExistingBusinessPath((service == BimContourCoreServiceKind.Value) ? BimContourCoreUrls.Instance.GetCompanyServer() : BimContourCoreUrls.Instance.GetProjectControlServer(), modelName);
	}

	public static bool TryAddModelToProject(BimContourCoreServiceKind service, ExportDestinationPath path, Guid metaModelId)
	{
		if (path == null || path.IsEmpty || path.FolderId == Guid.Empty || metaModelId == Guid.Empty)
		{
			return false;
		}
		if (service != BimContourCoreServiceKind.Value && service != BimContourCoreServiceKind.Control)
		{
			return false;
		}
		string text = ((service == BimContourCoreServiceKind.Value) ? BimContourCoreUrls.Instance.GetCompanyServer() : BimContourCoreUrls.Instance.GetProjectControlServer());
		try
		{
			using HttpClient httpClient = new HttpClient
			{
				Timeout = TimeSpan.FromMinutes(2.0)
			};
			AuthManager.Instance.SetAuthorization(httpClient);
			using StringContent content = new StringContent(JsonConvert.SerializeObject(new
			{
				projectId = path.ProjectId,
				folderId = path.FolderId,
				modelId = metaModelId
			}), Encoding.UTF8, "application/json");
			string requestUri = text + "/api/app/project/model/add";
			HttpResponseMessage result = httpClient.PutAsync(requestUri, content).GetAwaiter().GetResult();
			string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
			if (result.IsSuccessStatusCode)
			{
				Logger.Info("Model {0} added to {1} project {2} folder {3}", metaModelId, service, path.ProjectId, path.FolderId);
				return true;
			}
			if (result2 != null && result2.IndexOf("already exist", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				Logger.Info("Model already exists in target folder ({0})", service);
				return true;
			}
			Logger.Warn("Failed to add model to {0}: {1} {2}", service, result.StatusCode, result2);
			return false;
		}
		catch (Exception exception)
		{
			Logger.Error(exception, "TryAddModelToProject failed for {0}", service);
			return false;
		}
	}

	private static ObservableCollection<DestinationTreeNode> LoadBusinessTree(string baseUrl)
	{
		ObservableCollection<DestinationTreeNode> observableCollection = new ObservableCollection<DestinationTreeNode>();
		Guid guid = AuthManager.Instance?.SelectedCompany?.Id ?? Guid.Empty;
		if (guid == Guid.Empty)
		{
			return observableCollection;
		}
		try
		{
			foreach (ProjectDto item in FetchBusinessProjects(baseUrl, guid))
			{
				DestinationTreeNode destinationTreeNode = new DestinationTreeNode(item.Id, Guid.Empty, item.Name, isProject: true, canSelect: false);
				foreach (FolderDto item2 in item.Folders ?? new ObservableCollection<FolderDto>())
				{
					DestinationTreeNode destinationTreeNode2 = BuildBusinessFolderNodeForSend(item2, item.Id);
					if (destinationTreeNode2 != null)
					{
						destinationTreeNode.Children.Add(destinationTreeNode2);
					}
				}
				if (destinationTreeNode.Children.Count > 0)
				{
					observableCollection.Add(destinationTreeNode);
				}
			}
		}
		catch (Exception exception)
		{
			Logger.Warn(exception, "Failed to load business projects from {0}", baseUrl);
		}
		return observableCollection;
	}

	private static DestinationTreeNode BuildBusinessFolderNodeForSend(FolderDto folder, Guid projectId)
	{
		DestinationTreeNode destinationTreeNode = new DestinationTreeNode(projectId, folder.Id, folder.Name, isProject: false, folder.CanSendModel);
		foreach (FolderDto item in folder.Folders ?? new ObservableCollection<FolderDto>())
		{
			DestinationTreeNode destinationTreeNode2 = BuildBusinessFolderNodeForSend(item, projectId);
			if (destinationTreeNode2 != null)
			{
				destinationTreeNode.Children.Add(destinationTreeNode2);
			}
		}
		if (!destinationTreeNode.CanSelect && destinationTreeNode.Children.Count == 0)
		{
			return null;
		}
		return destinationTreeNode;
	}

	private static List<ProjectDto> FetchBusinessProjects(string baseUrl, Guid companyId)
	{
		using HttpClient httpClient = new HttpClient
		{
			Timeout = TimeSpan.FromSeconds(60.0)
		};
		AuthManager.Instance.SetAuthorization(httpClient);
		string requestUri = $"{baseUrl}/api/app/project/{companyId}/byCompanyId";
		HttpResponseMessage result = httpClient.GetAsync(requestUri).GetAwaiter().GetResult();
		if (!result.IsSuccessStatusCode)
		{
			Logger.Warn("Projects request failed ({0}): {1}", baseUrl, result.StatusCode);
			return new List<ProjectDto>();
		}
		return JsonConvert.DeserializeObject<List<ProjectDto>>(result.Content.ReadAsStringAsync().GetAwaiter().GetResult()) ?? new List<ProjectDto>();
	}

	private static ExportDestinationPath FindExistingBusinessPath(string baseUrl, string modelName)
	{
		try
		{
			Guid id = AuthManager.Instance.SelectedCompany.Id;
			foreach (ProjectDto item in FetchBusinessProjects(baseUrl, id))
			{
				foreach (FolderDto item2 in item.Folders ?? new ObservableCollection<FolderDto>())
				{
					ExportDestinationPath exportDestinationPath = FindModelInFolder(item2, item, modelName);
					if (exportDestinationPath != null)
					{
						return exportDestinationPath;
					}
				}
			}
		}
		catch (Exception exception)
		{
			Logger.Warn(exception, "FindExistingBusinessPath failed");
		}
		return ExportDestinationPath.Empty;
	}

	private static ExportDestinationPath FindModelInFolder(FolderDto folder, ProjectDto project, string modelName)
	{
		if (folder.Models != null)
		{
			foreach (ModelDto model in folder.Models)
			{
				if (string.Equals(model.Name, modelName, StringComparison.OrdinalIgnoreCase))
				{
					return new ExportDestinationPath
					{
						ProjectId = project.Id,
						FolderId = folder.Id,
						ProjectName = project.Name,
						FolderName = folder.Name
					};
				}
			}
		}
		foreach (FolderDto item in folder.Folders ?? new ObservableCollection<FolderDto>())
		{
			ExportDestinationPath exportDestinationPath = FindModelInFolder(item, project, modelName);
			if (exportDestinationPath != null)
			{
				return exportDestinationPath;
			}
		}
		return null;
	}
}
