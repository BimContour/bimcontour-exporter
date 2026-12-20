using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace BimContourCore.Storage.Shared;

internal interface IStorage
{
	Task<(long FullSize, long CompressedSize)> UploadObjectAsync<T>(IFullAccessStorageFile file, T obj, CancellationToken cancellationToken = default(CancellationToken));

	Task<T> DownloadObjectAsync<T>(IReadonlyStorageFile file, CancellationToken cancellationToken = default(CancellationToken));

	Task<T> DownloadObjectOrNullAsync<T>(IReadonlyStorageFile file, CancellationToken cancellationToken = default(CancellationToken));

	Task<(long FullSize, long CompressedSize)> UploadAsync(IFullAccessStorageFile file, Stream stream, CancellationToken cancellationToken = default(CancellationToken));

	Task DownloadAsync(IReadonlyStorageFile file, Stream outStream, CancellationToken cancellationToken = default(CancellationToken));

	Task DownloadAsync(IReadonlyStorageFile file, string localFilePath, CancellationToken cancellationToken = default(CancellationToken));

	Task DeleteAsync(IFullAccessStorageFile file, CancellationToken cancellationToken = default(CancellationToken));

	Task DeleteManyAsync(IEnumerable<IReadonlyStorageFile> files, CancellationToken cancellationToken = default(CancellationToken));

	Task<bool> CopyAsync(IReadonlyStorageFile fromFile, IFullAccessStorageFile toFile, CancellationToken cancellationToken = default(CancellationToken));

	Task<long> GetSizeAsync(IEnumerable<IReadonlyStorageFile> files, CancellationToken cancellationToken = default(CancellationToken));

	Task<bool> ExistsAsync(IReadonlyStorageFile file, CancellationToken cancellationToken = default(CancellationToken));

	Task CheckBucketExists(string bucketName, CancellationToken cancellationToken = default(CancellationToken));
}
