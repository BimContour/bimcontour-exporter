using System.Data;

namespace Volo.Abp.Uow;

internal class AbpUnitOfWorkDefaultOptions
{
	public UnitOfWorkTransactionBehavior TransactionBehavior { get; set; }

	public IsolationLevel? IsolationLevel { get; set; }

	public int? Timeout { get; set; }

	internal AbpUnitOfWorkOptions Normalize(AbpUnitOfWorkOptions options)
	{
		if (!options.IsolationLevel.HasValue)
		{
			options.IsolationLevel = IsolationLevel;
		}
		if (!options.Timeout.HasValue)
		{
			options.Timeout = Timeout;
		}
		return options;
	}

	public bool CalculateIsTransactional(bool autoValue)
	{
		return TransactionBehavior switch
		{
			UnitOfWorkTransactionBehavior.Enabled => true, 
			UnitOfWorkTransactionBehavior.Disabled => false, 
			UnitOfWorkTransactionBehavior.Auto => autoValue, 
			_ => throw new AbpException("Not implemented TransactionBehavior value: " + TransactionBehavior), 
		};
	}
}
