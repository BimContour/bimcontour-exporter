using System.Collections.Generic;
using System.Globalization;
using BimContour.Export.Revit.Resources;

namespace BimContour.Export.Revit.Localization;

public class ResxLocalizationProvider : ILocalizationProvider
{
	private IEnumerable<CultureInfo> _cultures;

	public IEnumerable<CultureInfo> Cultures
	{
		get
		{
			IEnumerable<CultureInfo> enumerable = _cultures;
			if (enumerable == null)
			{
				List<CultureInfo> list = new List<CultureInfo>
				{
					new CultureInfo("ru-RU"),
					new CultureInfo("en-US")
				};
				IEnumerable<CultureInfo> enumerable2 = list;
				_cultures = list;
				enumerable = enumerable2;
			}
			return enumerable;
		}
	}

	public object Localize(string key)
	{
		return Strings.ResourceManager.GetObject(key);
	}
}
