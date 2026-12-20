using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using MaterialDesignColors.Recommended;

namespace MaterialDesignColors;

internal static class SwatchHelper
{
	public static IEnumerable<ISwatch> Swatches { get; } = new ISwatch[19]
	{
		new RedSwatch(),
		new PinkSwatch(),
		new PurpleSwatch(),
		new DeepPurpleSwatch(),
		new IndigoSwatch(),
		new BlueSwatch(),
		new LightBlueSwatch(),
		new CyanSwatch(),
		new TealSwatch(),
		new GreenSwatch(),
		new LightGreenSwatch(),
		new LimeSwatch(),
		new YellowSwatch(),
		new AmberSwatch(),
		new OrangeSwatch(),
		new DeepOrangeSwatch(),
		new BrownSwatch(),
		new GreySwatch(),
		new BlueGreySwatch()
	};

	public static IDictionary<MaterialDesignColor, Color> Lookup { get; } = Swatches.SelectMany((ISwatch o) => o.Lookup).ToDictionary((KeyValuePair<MaterialDesignColor, Color> o) => o.Key, (KeyValuePair<MaterialDesignColor, Color> o) => o.Value);
}
