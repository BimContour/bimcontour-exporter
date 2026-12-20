using System;
using Newtonsoft.Json.Linq;

namespace BimContour.Export.Domain.Metadata;

public class MetaElement
{
	public JToken Meta { get; set; }

	public Guid Guid { get; set; }

	public string Name { get; set; }

	public int Id { get; set; }

	public MetaElement()
	{
	}

	public MetaElement(int id, JToken meta)
	{
		Meta = meta;
		Id = id;
	}
}
