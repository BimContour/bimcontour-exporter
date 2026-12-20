using System.Collections.Generic;
using System.Threading;

namespace BimContourCore.Storage.Shared;

internal interface IStorageUtility
{
	IAsyncEnumerable<string> GetListNamesOfEmptyFilesAsync(string bucketName, CancellationToken cancellationToken = default(CancellationToken));

	IAsyncEnumerable<string> GetListNamesOfFilesAsync(string bucketName, CancellationToken cancellationToken = default(CancellationToken));
}
