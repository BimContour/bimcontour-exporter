using System;
using System.IO;
using System.Text.Json;

namespace Microsoft.Extensions.Configuration.Json;

internal class JsonConfigurationProvider : FileConfigurationProvider
{
	public JsonConfigurationProvider(JsonConfigurationSource source)
		: base(source)
	{
	}

	public override void Load(Stream stream)
	{
		try
		{
			Data = JsonConfigurationFileParser.Parse(stream);
		}
		catch (JsonException innerException)
		{
			throw new FormatException(_003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003ESR.Error_JSONParseError, innerException);
		}
	}
}
