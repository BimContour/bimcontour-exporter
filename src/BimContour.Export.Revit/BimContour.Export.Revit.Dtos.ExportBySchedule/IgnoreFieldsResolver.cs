using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace BimContour.Export.Revit.Dtos.ExportBySchedule;

public class IgnoreFieldsResolver : DefaultContractResolver
{
	protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
	{
		List<JsonProperty> list = (from p in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where p.CanRead && p.CanWrite
			select base.CreateProperty(p, memberSerialization)).ToList();
		foreach (JsonProperty item in list)
		{
			PropertyInfo property = type.GetProperty(item.PropertyName);
			if (property != null && property.GetCustomAttribute<JsonIgnoreAttribute>() != null)
			{
				item.Ignored = true;
			}
		}
		return list;
	}

	protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
	{
		JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
		if (member.MemberType == MemberTypes.Field)
		{
			jsonProperty.Ignored = true;
		}
		return jsonProperty;
	}
}
