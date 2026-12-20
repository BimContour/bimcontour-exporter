using System.ComponentModel;
using System.Linq.Dynamic.Core.Parser;
using System.Linq.Dynamic.Core.Validation;

namespace System.Linq.Dynamic.Core.TypeConverters;

internal class TypeConverterFactory : ITypeConverterFactory
{
	private readonly ParsingConfig _config;

	public TypeConverterFactory(ParsingConfig config)
	{
		_config = Check.NotNull(config, "config");
	}

	public TypeConverter GetConverter(Type type)
	{
		Check.NotNull(type, "type");
		if (_config.DateTimeIsParsedAsUTC && (type == typeof(DateTime) || type == typeof(DateTime?)))
		{
			return new CustomDateTimeConverter();
		}
		Type key = (TypeHelper.IsNullableType(type) ? TypeHelper.GetNonNullableType(type) : type);
		if (_config.TypeConverters != null && _config.TypeConverters.TryGetValue(key, out TypeConverter value))
		{
			return value;
		}
		return TypeDescriptor.GetConverter(type);
	}
}
