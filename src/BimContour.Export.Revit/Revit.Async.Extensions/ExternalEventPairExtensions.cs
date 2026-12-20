using System.Threading.Tasks;
using Revit.Async.Entities;
using Revit.Async.Interfaces;

namespace Revit.Async.Extensions;

internal static class ExternalEventPairExtensions
{
	public static async Task<TResult> RunAsync<TParameter, TResult>(this ExternalEventPair externalEventPair, TParameter parameter)
	{
		IGenericExternalEventHandler<TParameter, TResult> genericExternalEventHandler = (IGenericExternalEventHandler<TParameter, TResult>)externalEventPair.Handler;
		Task<TResult> task = genericExternalEventHandler.Prepare(parameter);
		(await externalEventPair.GetTrigger()).Raise();
		return await task;
	}
}
