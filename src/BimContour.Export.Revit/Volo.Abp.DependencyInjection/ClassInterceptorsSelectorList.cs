using System.Collections;
using System.Collections.Generic;

namespace Volo.Abp.DependencyInjection;

internal class ClassInterceptorsSelectorList : List<NamedTypeSelector>, IClassInterceptorsSelectorList, IList<NamedTypeSelector>, ICollection<NamedTypeSelector>, IEnumerable<NamedTypeSelector>, IEnumerable
{
}
