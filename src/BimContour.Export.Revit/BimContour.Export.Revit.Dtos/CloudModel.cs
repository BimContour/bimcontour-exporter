using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace BimContour.Export.Revit.Dtos;

public class CloudModel : INotifyPropertyChanged
{
	[JsonIgnore]
	public CloudUpdater Cloud;

	public event PropertyChangedEventHandler PropertyChanged;

	public virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public CloudModel()
	{
		Cloud = new CloudUpdater();
	}
}
