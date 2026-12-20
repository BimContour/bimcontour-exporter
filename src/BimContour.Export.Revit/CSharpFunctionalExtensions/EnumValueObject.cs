using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CSharpFunctionalExtensions;

internal abstract class EnumValueObject<TEnumeration, TId> : ValueObject where TEnumeration : EnumValueObject<TEnumeration, TId> where TId : struct
{
	private static readonly Dictionary<TId, TEnumeration> EnumerationsById = GetEnumerations().ToDictionary((TEnumeration e) => e.Id);

	private static readonly Dictionary<string, TEnumeration> EnumerationsByName = GetEnumerations().ToDictionary((TEnumeration e) => e.Name);

	public TId Id { get; protected set; }

	public string Name { get; protected set; }

	protected EnumValueObject(TId id, string name)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("The name cannot be null or empty");
		}
		Id = id;
		Name = name;
	}

	public static bool operator ==(EnumValueObject<TEnumeration, TId> a, TId b)
	{
		return a?.Id.Equals(b) ?? false;
	}

	public static bool operator !=(EnumValueObject<TEnumeration, TId> a, TId b)
	{
		return !(a == b);
	}

	public static bool operator ==(TId a, EnumValueObject<TEnumeration, TId> b)
	{
		return b == a;
	}

	public static bool operator !=(TId a, EnumValueObject<TEnumeration, TId> b)
	{
		return !(b == a);
	}

	public static Maybe<TEnumeration> FromId(TId id)
	{
		return EnumerationsById.ContainsKey(id) ? EnumerationsById[id] : null;
	}

	public static Maybe<TEnumeration> FromName(string name)
	{
		return EnumerationsByName.ContainsKey(name) ? EnumerationsByName[name] : null;
	}

	protected override IEnumerable<object> GetEqualityComponents()
	{
		yield return Id;
	}

	private static TEnumeration[] GetEnumerations()
	{
		Type typeFromHandle = typeof(TEnumeration);
		return (from info in typeFromHandle.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public)
			where info.FieldType == typeof(TEnumeration)
			select (TEnumeration)info.GetValue(null)).ToArray();
	}
}
internal abstract class EnumValueObject<TEnumeration> : ValueObject where TEnumeration : EnumValueObject<TEnumeration>
{
	private static readonly Dictionary<string, TEnumeration> Enumerations = GetEnumerations().ToDictionary((TEnumeration e) => e.Id);

	public static IEnumerable<TEnumeration> All = Enumerations.Values;

	public virtual string Id { get; protected set; }

	protected EnumValueObject(string id)
	{
		if (string.IsNullOrWhiteSpace(id))
		{
			throw new ArgumentException("The enum key cannot be null or empty");
		}
		Id = id;
	}

	public static bool operator ==(EnumValueObject<TEnumeration> a, string b)
	{
		if ((object)a == null && b == null)
		{
			return true;
		}
		if ((object)a == null || b == null)
		{
			return false;
		}
		return a.Id.Equals(b);
	}

	public static bool operator !=(EnumValueObject<TEnumeration> a, string b)
	{
		return !(a == b);
	}

	public static bool operator ==(string a, EnumValueObject<TEnumeration> b)
	{
		return b == a;
	}

	public static bool operator !=(string a, EnumValueObject<TEnumeration> b)
	{
		return !(b == a);
	}

	public static Maybe<TEnumeration> FromId(string id)
	{
		return Enumerations.ContainsKey(id) ? Enumerations[id] : null;
	}

	public static bool Is(string possibleKey)
	{
		return All.Select((TEnumeration e) => e.Id).Contains(possibleKey);
	}

	public override string ToString()
	{
		return Id;
	}

	protected override IEnumerable<object> GetEqualityComponents()
	{
		yield return Id;
	}

	private static TEnumeration[] GetEnumerations()
	{
		Type typeFromHandle = typeof(TEnumeration);
		return (from info in typeFromHandle.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public)
			where info.FieldType == typeof(TEnumeration)
			select (TEnumeration)info.GetValue(null)).ToArray();
	}
}
