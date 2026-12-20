namespace BimContourCore.Domain.Shared.Utils;

internal class FileIndexWithProps
{
	public long StartMetaBound { get; set; }

	public long EndMetaBound { get; set; }

	public string Parameter { get; set; }

	public int ParameterInt { get; set; }

	public FileIndexWithProps(string parameter, long startMetaBound, long endMetaBound, int parameterInt)
	{
		StartMetaBound = startMetaBound;
		EndMetaBound = endMetaBound;
		Parameter = parameter;
		ParameterInt = parameterInt;
	}
}
