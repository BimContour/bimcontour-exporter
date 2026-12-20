using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BimContour.Export.Domain.GeometryData;

public class JsonGeometryElementDataConverter : JsonConverter
{
	public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
	{
		if (!(value is GeometryElementData geometryElementData))
		{
			return;
		}
		writer.WriteStartObject();
		if (geometryElementData.Parent != -1)
		{
			writer.WritePropertyName("Parent");
			writer.WriteValue(geometryElementData.Parent);
		}
		if (geometryElementData.BoundingBox != null && geometryElementData.BoundingBox.Length != 0)
		{
			writer.WritePropertyName("BoundingBox");
			writer.WriteStartArray();
			double[] boundingBox = geometryElementData.BoundingBox;
			foreach (double value2 in boundingBox)
			{
				writer.WriteValue(value2);
			}
			writer.WriteEndArray();
		}
		if (geometryElementData.SubElements != null && geometryElementData.SubElements.Length != 0)
		{
			writer.WritePropertyName("SubElements");
			writer.WriteStartArray();
			int[] subElements = geometryElementData.SubElements;
			foreach (int value3 in subElements)
			{
				writer.WriteValue(value3);
			}
			writer.WriteEndArray();
		}
		if (geometryElementData.Buffers != null)
		{
			writer.WritePropertyName("Buffers");
			writer.WriteStartObject();
			foreach (KeyValuePair<string, List<int>> buffer in geometryElementData.Buffers)
			{
				writer.WritePropertyName(buffer.Key);
				writer.WriteStartArray();
				foreach (int item in buffer.Value)
				{
					writer.WriteValue(item);
				}
				writer.WriteEndArray();
			}
			writer.WriteEndObject();
		}
		writer.WriteEndObject();
	}

	public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
	{
		JToken jToken = JToken.ReadFrom(reader);
		GeometryElementData geometryElementData = new GeometryElementData();
		double[] boundingBox = jToken.Value<double[]>("BoundingBox");
		int[] subElements = jToken.Value<int[]>("SubElements");
		Dictionary<string, List<int>> buffers = jToken.Value<Dictionary<string, List<int>>>("Buffers");
		geometryElementData.BoundingBox = boundingBox;
		geometryElementData.SubElements = subElements;
		geometryElementData.Buffers = buffers;
		return geometryElementData;
	}

	public override bool CanConvert(Type objectType)
	{
		return true;
	}
}
