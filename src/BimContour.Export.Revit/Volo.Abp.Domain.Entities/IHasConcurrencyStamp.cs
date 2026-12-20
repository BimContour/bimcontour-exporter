namespace Volo.Abp.Domain.Entities;

internal interface IHasConcurrencyStamp
{
	string ConcurrencyStamp { get; set; }
}
