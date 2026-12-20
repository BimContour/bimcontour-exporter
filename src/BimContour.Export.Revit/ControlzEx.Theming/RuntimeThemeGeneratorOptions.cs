namespace ControlzEx.Theming;

internal class RuntimeThemeGeneratorOptions
{
	public bool UseHSL { get; set; }

	public virtual RuntimeThemeOptions CreateRuntimeThemeOptions(bool isHighContrast, ThemeGenerator.ThemeGeneratorParameters? generatorParameters, ThemeGenerator.ThemeGeneratorBaseColorScheme? baseColorScheme)
	{
		return new RuntimeThemeOptions(UseHSL, isHighContrast, generatorParameters, baseColorScheme);
	}
}
