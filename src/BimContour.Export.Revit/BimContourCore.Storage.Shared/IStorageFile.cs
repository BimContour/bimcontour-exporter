namespace BimContourCore.Storage.Shared;

internal interface IStorageFile
{
	string Name { get; }

	string Type { get; }

	bool Compressed { get; }

	bool ToCamelCase { get; }
}
