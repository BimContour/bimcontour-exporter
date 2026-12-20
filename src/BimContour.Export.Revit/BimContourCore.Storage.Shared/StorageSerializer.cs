using System;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Text.Unicode;
using System.Threading;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace BimContourCore.Storage.Shared;

internal class StorageSerializer : IStorageSerializer, ITransientDependency
{
	private static readonly JavaScriptEncoder Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);

	private static readonly JsonSerializerOptions JsonSerializerOptions = new JsonSerializerOptions
	{
		NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
		Encoder = Encoder,
		TypeInfoResolver = CreateResolver()
	};

	private static readonly JsonSerializerOptions JsonSerializerCamelCaseOptions = new JsonSerializerOptions
	{
		NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		Encoder = Encoder,
		TypeInfoResolver = CreateResolver()
	};

	private static IJsonTypeInfoResolver CreateResolver()
	{
		DefaultJsonTypeInfoResolver defaultJsonTypeInfoResolver = new DefaultJsonTypeInfoResolver();
		defaultJsonTypeInfoResolver.Modifiers.Add(OmitNulls);
		return defaultJsonTypeInfoResolver;
	}

	private static void OmitNulls(JsonTypeInfo typeInfo)
	{
		if (typeInfo.Kind != JsonTypeInfoKind.Object)
		{
			return;
		}
		foreach (JsonPropertyInfo property in typeInfo.Properties)
		{
			OmitWhenNullAttribute omitWhenNullAttribute = property.AttributeProvider?.GetCustomAttributes(typeof(OmitWhenNullAttribute), inherit: true).OfType<OmitWhenNullAttribute>().FirstOrDefault();
			if (omitWhenNullAttribute == null)
			{
				continue;
			}
			string typeNamespacePrefix = omitWhenNullAttribute.TypeNamespacePrefix;
			if (typeNamespacePrefix != null)
			{
				string text = typeInfo.Type.Namespace;
				if (text == null || !text.StartsWith(typeNamespacePrefix, StringComparison.Ordinal))
				{
					continue;
				}
			}
			property.ShouldSerialize = (object _, object? value) => value != null;
		}
	}

	Task IStorageSerializer.SerializeAsync<T>(T obj, Stream outStream, CancellationToken cancellationToken, bool toCamelCase)
	{
		JsonSerializerOptions options = JsonSerializerOptions;
		if (toCamelCase)
		{
			options = JsonSerializerCamelCaseOptions;
		}
		return JsonSerializer.SerializeAsync(outStream, obj, options, cancellationToken);
	}

	async Task<T?> IStorageSerializer.DeserializeAsync<T>(Stream stream, CancellationToken cancellationToken) where T : default
	{
		stream.Position = 0L;
		return await JsonSerializer.DeserializeAsync<T>(stream, JsonSerializerOptions, cancellationToken);
	}

	async Task<T?> IStorageSerializer.DeserializeOrNullAsync<T>(Stream stream, CancellationToken cancellationToken) where T : default
	{
		stream.Position = 0L;
		if (stream.Length == 0)
		{
			return default;
		}
		return await JsonSerializer.DeserializeAsync<T>(stream, JsonSerializerOptions, cancellationToken);
	}
}
