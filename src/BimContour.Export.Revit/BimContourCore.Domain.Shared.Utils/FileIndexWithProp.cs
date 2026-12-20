namespace BimContourCore.Domain.Shared.Utils;

internal class FileIndexWithProp
{
	public long StartMetaBound { get; set; }

	public long EndMetaBound { get; set; }

	public string Parameter { get; set; }

	public FileIndexWithProp(string parameter, long startMetaBound, long endMetaBound)
	{
		StartMetaBound = startMetaBound;
		EndMetaBound = endMetaBound;
		Parameter = parameter;
	}
}
