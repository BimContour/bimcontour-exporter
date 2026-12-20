using Newtonsoft.Json;

namespace BimContour.Export.Domain.Services;

public interface IMetadataFactory
{
	IStorage StorageElements { get; }

	IConcurrentStorage ConcurrentStorage { get; }

	void FetchGeneralElementMetadata(object el, JsonTextWriter writer, bool isRef);

	void FetchInnerElementMetadata(object el, JsonTextWriter writer, int idx = -1, bool isRef = false);
}
