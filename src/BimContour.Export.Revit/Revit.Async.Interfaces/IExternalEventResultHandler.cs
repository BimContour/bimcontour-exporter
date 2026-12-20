using System;

namespace Revit.Async.Interfaces;

public interface IExternalEventResultHandler<in TResult>
{
	void Cancel();

	void SetResult(TResult result);

	void ThrowException(Exception exception);
}
