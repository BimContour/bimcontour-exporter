namespace Volo.Abp;

internal class NamedObject
{
	public string Name { get; }

	public NamedObject(string name)
	{
		Name = Check.NotNullOrWhiteSpace(name, "name");
	}
}
