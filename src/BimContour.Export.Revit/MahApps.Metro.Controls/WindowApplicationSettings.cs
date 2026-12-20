using System.Configuration;
using System.Windows;
using ControlzEx.Standard;

namespace MahApps.Metro.Controls;

internal class WindowApplicationSettings : ApplicationSettingsBase, IWindowPlacementSettings
{
	[UserScopedSetting]
	public WINDOWPLACEMENT Placement
	{
		get
		{
			if (this["Placement"] != null)
			{
				return (WINDOWPLACEMENT)this["Placement"];
			}
			return null;
		}
		set
		{
			this["Placement"] = value;
		}
	}

	[UserScopedSetting]
	public bool UpgradeSettings
	{
		get
		{
			try
			{
				if (this["UpgradeSettings"] != null)
				{
					return (bool)this["UpgradeSettings"];
				}
			}
			catch (ConfigurationErrorsException ex)
			{
				string text = null;
				while (ex != null && (text = ex.Filename) == null)
				{
					ex = ex.InnerException as ConfigurationErrorsException;
				}
				throw new MahAppsException("The settings file '" + (text ?? "<unknown>") + "' seems to be corrupted", ex);
			}
			return true;
		}
		set
		{
			this["UpgradeSettings"] = value;
		}
	}

	public WindowApplicationSettings(Window window)
		: base(window.GetType().FullName)
	{
	}

	void IWindowPlacementSettings.Reload()
	{
		Reload();
	}
}
