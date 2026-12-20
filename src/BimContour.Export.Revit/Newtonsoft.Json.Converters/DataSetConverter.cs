using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Converters;

[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresUnreferencedCode("Newtonsoft.Json relies on reflection over types that may be removed when trimming.")]
[_003C8b49fe53_002D8c3d_002D48f9_002Db341_002Dcaeedeff32a2_003ERequiresDynamicCode("Newtonsoft.Json relies on dynamically creating types that may not be available with Ahead of Time compilation.")]
internal class DataSetConverter : JsonConverter
{
	public override void WriteJson(JsonWriter writer, object? value, JsonSerializer serializer)
	{
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		DataSet dataSet = (DataSet)value;
		DefaultContractResolver defaultContractResolver = serializer.ContractResolver as DefaultContractResolver;
		DataTableConverter dataTableConverter = new DataTableConverter();
		writer.WriteStartObject();
		foreach (DataTable table in dataSet.Tables)
		{
			writer.WritePropertyName((defaultContractResolver != null) ? defaultContractResolver.GetResolvedPropertyName(table.TableName) : table.TableName);
			dataTableConverter.WriteJson(writer, table, serializer);
		}
		writer.WriteEndObject();
	}

	public override object? ReadJson(JsonReader reader, Type objectType, object? existingValue, JsonSerializer serializer)
	{
		if (reader.TokenType == JsonToken.Null)
		{
			return null;
		}
		DataSet dataSet = ((objectType == typeof(DataSet)) ? new DataSet() : ((DataSet)Activator.CreateInstance(objectType)));
		DataTableConverter dataTableConverter = new DataTableConverter();
		reader.ReadAndAssert();
		while (reader.TokenType == JsonToken.PropertyName)
		{
			DataTable dataTable = dataSet.Tables[(string)reader.Value];
			bool flag = dataTable != null;
			dataTable = (DataTable)dataTableConverter.ReadJson(reader, typeof(DataTable), dataTable, serializer);
			if (!flag)
			{
				dataSet.Tables.Add(dataTable);
			}
			reader.ReadAndAssert();
		}
		return dataSet;
	}

	public override bool CanConvert(Type valueType)
	{
		return typeof(DataSet).IsAssignableFrom(valueType);
	}
}
