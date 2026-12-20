using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BimContourCore.Storage.Shared;

internal interface IStorageCompressor
{
	Task CompressAsync(Stream inStream, Stream outStream, CancellationToken cancellationToken = default(CancellationToken));

	Task DecompressAsync(Stream inStream, Stream outStream, CancellationToken cancellationToken = default(CancellationToken));
}
