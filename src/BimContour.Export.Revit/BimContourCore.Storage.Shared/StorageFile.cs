namespace BimContourCore.Storage.Shared;

internal class StorageFile : IFullAccessStorageFile, IReadonlyStorageFile, IStorageFile
{
	public string Name { get; }

	public string Type { get; }

	public bool Compressed { get; }

	public bool ToCamelCase { get; }

	protected StorageFile(string name, string type, bool compressed, bool toCamelCase)
	{
		Name = name;
		Type = type;
		Compressed = compressed;
		ToCamelCase = toCamelCase;
	}

	public static IFullAccessStorageFile IgnoreCompressing(string name, string type, bool toCamelCase = false)
	{
		return new StorageFile(name, type, compressed: false, toCamelCase);
	}

	public static IFullAccessStorageFile Compressing(string name, string type, bool toCamelCase = false)
	{
		return new StorageFile(name, type, compressed: true, toCamelCase);
	}
}
