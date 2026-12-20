using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BimContourCore.Storage.Shared;

internal interface IStorageSerializer
{
	Task SerializeAsync<T>(T obj, Stream outStream, CancellationToken cancellationToken = default(CancellationToken), bool toCamelCase = false);

	Task<T?> DeserializeAsync<T>(Stream stream, CancellationToken cancellationToken = default(CancellationToken));

	Task<T?> DeserializeOrNullAsync<T>(Stream stream, CancellationToken cancellationToken = default(CancellationToken));
}
