using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace BimContour.Export.Revit.Localization;

public class LocalizationManager
{
	private static LocalizationManager _localizationManager;

	public static LocalizationManager Instance => _localizationManager ?? (_localizationManager = new LocalizationManager());

	public CultureInfo CurrentCulture
	{
		get
		{
			return Thread.CurrentThread.CurrentUICulture;
		}
		set
		{
			Thread.CurrentThread.CurrentCulture = value;
			Thread.CurrentThread.CurrentUICulture = value;
			CultureInfo.DefaultThreadCurrentCulture = value;
			CultureInfo.DefaultThreadCurrentUICulture = value;
			OnCultureChanged();
		}
	}

	public IEnumerable<CultureInfo> Cultures => LocalizationProvider?.Cultures ?? Enumerable.Empty<CultureInfo>();

	public ILocalizationProvider LocalizationProvider { get; set; }

	public event EventHandler CultureChanged;

	private LocalizationManager()
	{
	}

	private void OnCultureChanged()
	{
		CultureChanged?.Invoke(this, EventArgs.Empty);
	}

	public object Localize(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return "[NULL]";
		}
		return LocalizationProvider?.Localize(key) ?? ("[" + key + "]");
	}
}
