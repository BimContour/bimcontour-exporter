using System;
using System.Threading.Tasks;

namespace Revit.Async.Interfaces;

internal interface IRevitTask : IDisposable
{
	Task<TResult> Raise<THandler, TParameter, TResult>(TParameter parameter) where THandler : IGenericExternalEventHandler<TParameter, TResult>;

	void Register<TParameter, TResult>(IGenericExternalEventHandler<TParameter, TResult> handler);
}
