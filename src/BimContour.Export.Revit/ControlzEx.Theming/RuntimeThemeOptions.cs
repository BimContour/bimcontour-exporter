namespace ControlzEx.Theming;

internal class RuntimeThemeOptions
{
	public bool UseHSL { get; }

	public bool IsHighContrast { get; }

	public ThemeGenerator.ThemeGeneratorParameters? GeneratorParameters { get; }

	public ThemeGenerator.ThemeGeneratorBaseColorScheme? BaseColorScheme { get; }

	public RuntimeThemeOptions(bool useHSL, bool isHighContrast, ThemeGenerator.ThemeGeneratorParameters? generatorParameters, ThemeGenerator.ThemeGeneratorBaseColorScheme? baseColorScheme)
	{
		UseHSL = useHSL;
		IsHighContrast = isHighContrast;
		GeneratorParameters = generatorParameters;
		BaseColorScheme = baseColorScheme;
	}
}
