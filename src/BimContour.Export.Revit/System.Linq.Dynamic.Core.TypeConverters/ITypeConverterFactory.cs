using System.ComponentModel;

namespace System.Linq.Dynamic.Core.TypeConverters;

internal interface ITypeConverterFactory
{
	TypeConverter GetConverter(Type type);
}
