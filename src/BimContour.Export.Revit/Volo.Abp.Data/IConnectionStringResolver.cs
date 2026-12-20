using System;
using System.Threading.Tasks;

namespace Volo.Abp.Data;

internal interface IConnectionStringResolver
{
	[Obsolete("Use ResolveAsync method.")]
	string Resolve(string? connectionStringName = null);

	Task<string> ResolveAsync(string? connectionStringName = null);
}
