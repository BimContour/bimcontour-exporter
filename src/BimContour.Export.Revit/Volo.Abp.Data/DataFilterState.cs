namespace Volo.Abp.Data;

internal class DataFilterState
{
	public bool IsEnabled { get; set; }

	public DataFilterState(bool isEnabled)
	{
		IsEnabled = isEnabled;
	}

	public DataFilterState Clone()
	{
		return new DataFilterState(IsEnabled);
	}
}
