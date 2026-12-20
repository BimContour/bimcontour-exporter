using System;
using System.Collections.Generic;

namespace Volo.Abp.Domain.Entities.Events.Distributed;

[Serializable]
internal abstract class EtoBase
{
	public Dictionary<string, string> Properties { get; set; }

	protected EtoBase()
	{
		Properties = new Dictionary<string, string>();
	}
}
