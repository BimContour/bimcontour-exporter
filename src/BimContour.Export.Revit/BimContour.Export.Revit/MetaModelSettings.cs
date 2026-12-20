using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using BimContour.Export.Revit.Localization;

namespace BimContour.Export.Revit;

public class MetaModelSettings : INotifyPropertyChanged
{
	public static MetaModelSettings Instance { get; set; } = new MetaModelSettings();

	public string Description { get; set; } = LocalizationManager.Instance.Localize("ModelElementsData").ToString();

	public Guid ExternalModelId { get; set; }

	public Guid ExternalVersionId { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public MetaModelSettings()
	{
	}

	public MetaModelSettings(string description, Guid externalModelId, Guid externalVersionId)
	{
		Description = description;
		ExternalModelId = externalModelId;
		ExternalVersionId = externalVersionId;
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
