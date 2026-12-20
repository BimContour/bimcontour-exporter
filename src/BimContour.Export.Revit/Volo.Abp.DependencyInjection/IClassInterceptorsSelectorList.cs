using System.Collections;
using System.Collections.Generic;

namespace Volo.Abp.DependencyInjection;

internal interface IClassInterceptorsSelectorList : IList<NamedTypeSelector>, ICollection<NamedTypeSelector>, IEnumerable<NamedTypeSelector>, IEnumerable
{
}
