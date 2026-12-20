using System.Collections;
using System.Collections.Generic;
using System.Globalization;

namespace System.Linq.Dynamic.Core;

internal class GroupResult
{
	public dynamic Key { get; internal set; }

	public int Count { get; internal set; }

	public IEnumerable Items { get; internal set; }

	public IEnumerable<GroupResult>? Subgroups { get; internal set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{0} ({1})", ((object)Key).ToString(), Count);
	}
}
