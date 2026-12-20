namespace Volo.Abp;

internal interface IApplicationInfoAccessor
{
	string? ApplicationName { get; }

	string InstanceId { get; }
}
