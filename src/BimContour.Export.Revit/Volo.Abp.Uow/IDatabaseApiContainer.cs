using System;
using Volo.Abp.DependencyInjection;

namespace Volo.Abp.Uow;

internal interface IDatabaseApiContainer : IServiceProviderAccessor
{
	IDatabaseApi? FindDatabaseApi(string key);

	void AddDatabaseApi(string key, IDatabaseApi api);

	IDatabaseApi GetOrAddDatabaseApi(string key, Func<IDatabaseApi> factory);
}
