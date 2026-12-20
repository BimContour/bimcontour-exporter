namespace Volo.Abp.Threading;

internal interface IAmbientDataContext
{
	void SetData(string key, object? value);

	object? GetData(string key);
}
