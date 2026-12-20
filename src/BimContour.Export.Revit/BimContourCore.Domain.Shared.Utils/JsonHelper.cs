using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BimContourCore.Domain.Shared.Utils;

internal class JsonHelper
{
	public static T DeserializeFromFile<T>(string path)
	{
		using StreamReader reader = File.OpenText(path);
		JsonSerializer jsonSerializer = new JsonSerializer();
		return (T)jsonSerializer.Deserialize(reader, typeof(T));
	}

	public static IEnumerable<JToken> AllTokens(JObject obj)
	{
		Stack<JToken> toSearch = new Stack<JToken>(obj.Children());
		while (toSearch.Count > 0)
		{
			JToken inspected = toSearch.Pop();
			yield return inspected;
			foreach (JToken child in (IEnumerable<JToken>)inspected)
			{
				toSearch.Push(child);
			}
		}
	}

	public static T DeserializeFromFileAsStream<T>(string path)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
		using StreamReader reader = new StreamReader(fileStream, new UTF8Encoding());
		using JsonTextReader reader2 = new JsonTextReader(reader);
		JsonSerializer jsonSerializer = new JsonSerializer();
		T result = jsonSerializer.Deserialize<T>(reader2);
		fileStream.Close();
		return result;
	}

	public static List<(long, long)> GetJsonObjectsBounds(string path)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
		List<(long, long)> jsonObjectsBounds = GetJsonObjectsBounds(fileStream);
		fileStream.Close();
		return jsonObjectsBounds;
	}

	public static List<FileIndexWithProp> GetJsonObjectsBoundsWithProp(string path, long parameterOffset, int parameterLength)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
		List<FileIndexWithProp> jsonObjectsBoundsWithProp = GetJsonObjectsBoundsWithProp(fileStream, parameterOffset, parameterLength);
		fileStream.Close();
		return jsonObjectsBoundsWithProp;
	}

	public static List<FileIndexWithProps> GetJsonObjectsBoundsWithProps(string path, long parameterOffset, int parameterLength)
	{
		using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read);
		List<FileIndexWithProps> jsonObjectsBoundsWithProps = GetJsonObjectsBoundsWithProps(fileStream, parameterOffset, parameterLength);
		fileStream.Close();
		return jsonObjectsBoundsWithProps;
	}

	public static List<(long, long)> GetJsonObjectsBounds(Stream stream, int count = 0)
	{
		List<(long, long)> list = ((count == 0) ? new List<(long, long)>() : new List<(long, long)>(count));
		while (true)
		{
			int num = stream.ReadByte();
			if (num == -1)
			{
				break;
			}
			switch ((char)(ushort)num)
			{
			case '{':
			{
				long item = stream.Position - 1;
				int num2 = 1;
				while (true)
				{
					num = stream.ReadByte();
					if (num == -1)
					{
						break;
					}
					switch ((char)(ushort)num)
					{
					case '"':
						SkipString(stream);
						continue;
					case '{':
						num2++;
						continue;
					case '}':
						break;
					default:
						continue;
					}
					num2--;
					if (num2 == 0)
					{
						long position = stream.Position;
						list.Add((item, position));
						break;
					}
				}
				break;
			}
			case '"':
				SkipString(stream);
				break;
			}
		}
		return list;
	}

	private static int SkipString(Stream stream)
	{
		int num;
		while (true)
		{
			num = stream.ReadByte();
			if (num == -1)
			{
				break;
			}
			switch ((char)(ushort)num)
			{
			case '\\':
				num = stream.ReadByte();
				break;
			case '"':
				return num;
			}
		}
		return num;
	}

	public static List<FileIndexWithProp> GetJsonObjectsBoundsWithProp(Stream stream, long parameterOffset, int parameterLength, int count = 0)
	{
		List<FileIndexWithProp> list = ((count == 0) ? new List<FileIndexWithProp>() : new List<FileIndexWithProp>(count));
		while (true)
		{
			int num = stream.ReadByte();
			if (num == -1)
			{
				break;
			}
			char c = (char)num;
			if (c != '{')
			{
				continue;
			}
			long startMetaBound = stream.Position - 1;
			stream.Seek(parameterOffset, SeekOrigin.Current);
			byte[] array = new byte[parameterLength];
			int num2 = stream.Read(array, 0, parameterLength);
			string parameter = Encoding.UTF8.GetString(array);
			int num3 = 1;
			while (true)
			{
				num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				switch ((char)(ushort)num)
				{
				case '"':
					SkipString(stream);
					continue;
				case '{':
					num3++;
					continue;
				case '}':
					break;
				default:
					continue;
				}
				num3--;
				if (num3 == 0)
				{
					long position = stream.Position;
					list.Add(new FileIndexWithProp(parameter, startMetaBound, position));
					break;
				}
			}
		}
		return list;
	}

	public static List<FileIndexWithProps> GetJsonObjectsBoundsWithProps(Stream stream, long parameterOffset, int parameterLength, int count = 0)
	{
		List<FileIndexWithProps> list = ((count == 0) ? new List<FileIndexWithProps>() : new List<FileIndexWithProps>(count));
		while (true)
		{
			int num = stream.ReadByte();
			if (num == -1)
			{
				break;
			}
			char c = (char)num;
			if (c != '{')
			{
				continue;
			}
			long startMetaBound = stream.Position - 1;
			stream.Seek(parameterOffset, SeekOrigin.Current);
			byte[] array = new byte[parameterLength];
			int num2 = stream.Read(array, 0, parameterLength);
			string parameter = Encoding.UTF8.GetString(array);
			stream.Seek(11L, SeekOrigin.Current);
			char c2 = (char)stream.ReadByte();
			int parameterInt = (int)char.GetNumericValue(c2);
			int num3 = 1;
			while (true)
			{
				num = stream.ReadByte();
				if (num == -1)
				{
					break;
				}
				switch ((char)(ushort)num)
				{
				case '"':
					SkipString(stream);
					continue;
				case '{':
					num3++;
					continue;
				case '}':
					break;
				default:
					continue;
				}
				num3--;
				if (num3 == 0)
				{
					long position = stream.Position;
					list.Add(new FileIndexWithProps(parameter, startMetaBound, position, parameterInt));
					break;
				}
			}
		}
		return list;
	}

	public static void RemovePropertiesRecursively(JObject obj, string key)
	{
		obj.Remove(key);
		IEnumerable<JProperty> enumerable = obj.Properties();
		foreach (JProperty item in enumerable)
		{
			if (item.Value.Type == JTokenType.Object)
			{
				RemovePropertiesRecursively(item.Value as JObject, key);
			}
			if (item.Value.Type == JTokenType.Array)
			{
				RemovePropertiesRecursively(item.Value as JArray, key);
			}
			if (item.Value.Type == JTokenType.Property && item.Name == key)
			{
				item.Remove();
			}
		}
	}

	public static void RemovePropertiesRecursively(JArray arr, string key)
	{
		foreach (JToken item in arr)
		{
			if (item is JObject obj)
			{
				RemovePropertiesRecursively(obj, key);
			}
			if (item is JArray arr2)
			{
				RemovePropertiesRecursively(arr2, key);
			}
			if (item is JProperty jProperty && jProperty.Name == key)
			{
				jProperty.Remove();
			}
		}
	}

	public static IEnumerable<JObject> EnumerateJsonArrayFile(Stream fileStream)
	{
		using StreamReader streamReader = new StreamReader(fileStream, new UTF8Encoding());
		using JsonTextReader metaJsonTextReader = new JsonTextReader(streamReader);
		while (metaJsonTextReader.Read())
		{
			if (metaJsonTextReader.TokenType == JsonToken.StartObject)
			{
				JObject metaElement = JObject.Load(metaJsonTextReader);
				if (metaElement != null)
				{
					yield return metaElement;
				}
			}
		}
	}

	public static IEnumerable<List<JObject>> SplitJsonArrayFile(int MaxElementCount, Stream fileStream)
	{
		using StreamReader streamReader = new StreamReader(fileStream, new UTF8Encoding());
		using JsonTextReader metaJsonTextReader = new JsonTextReader(streamReader);
		bool canRead = true;
		bool yieldedAny = false;
		while (canRead)
		{
			List<JObject> metaElements = new List<JObject>();
			int j = 0;
			while (j < MaxElementCount)
			{
				while (canRead)
				{
					canRead = metaJsonTextReader.Read();
					if (metaJsonTextReader.TokenType == JsonToken.StartObject)
					{
						JObject metaElement = JObject.Load(metaJsonTextReader);
						if (metaElement != null)
						{
							metaElements.Add(metaElement);
							j++;
						}
						break;
					}
				}
				if (!canRead)
				{
					break;
				}
			}
			if ((metaElements.Count == 0) & yieldedAny)
			{
				break;
			}
			yieldedAny = true;
			yield return metaElements;
		}
	}
}
