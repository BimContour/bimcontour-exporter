using System.ComponentModel;

namespace BimContour.Export.Revit.Localization;

public class KeyLocalizationListener : BaseLocalizationListener, INotifyPropertyChanged
{
	private string Key { get; }

	private object[] Args { get; }

	public object Value
	{
		get
		{
			object obj = LocalizationManager.Instance.Localize(Key);
			if (obj is string && Args != null)
			{
				obj = string.Format((string)obj, Args);
			}
			return obj;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public KeyLocalizationListener(string key, object[] args)
	{
		Key = key;
		Args = args;
	}

	protected override void OnCultureChanged()
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("Value"));
	}
}
