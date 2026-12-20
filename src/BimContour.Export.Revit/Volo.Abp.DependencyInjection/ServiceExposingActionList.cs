using System;
using System.Collections.Generic;

namespace Volo.Abp.DependencyInjection;

internal class ServiceExposingActionList : List<Action<IOnServiceExposingContext>>
{
}
