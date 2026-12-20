using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BimContour.Export.Revit.Dtos.Analysis.ElementsTreeDto;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Dtos.Analysis;

public class BtcAnalysisResultDto : INotifyPropertyChanged
{
	[JsonIgnore]
	private List<Guid> _childAnalyzes;

	public Guid Id { get; set; }

	public string Name { get; set; }

	public Guid ProjId { get; set; }

	public Guid ModelId { get; set; }

	public string Version { get; set; }

	public int MetaModelVersionIndex { get; set; }

	public string VersionDisplay
	{
		get
		{
			string text;
			if (!ChildAnalyzes.IsNullOrEmpty())
			{
				text = Version;
				if (text == null)
				{
					return "";
				}
			}
			else
			{
				text = $"V{MetaModelVersionIndex}.{Version}";
			}
			return text;
		}
	}

	public List<InstanceElsTreeDto> Instances { get; set; }

	public List<CategoryElsTreeDto> Categoties { get; set; }

	public List<Guid> ChildAnalyzes
	{
		get
		{
			return _childAnalyzes;
		}
		set
		{
			_childAnalyzes = value;
			OnPropertyChanged("VersionDisplay");
			OnPropertyChanged("ChildAnalyzes");
		}
	}

	public ResultTreesDto Trees { get; set; } = new ResultTreesDto();

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
