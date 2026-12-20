using System;
using System.Collections.Generic;

namespace Volo.Abp.Reflection;

internal interface ITypeFinder
{
	IReadOnlyList<Type> Types { get; }
}
