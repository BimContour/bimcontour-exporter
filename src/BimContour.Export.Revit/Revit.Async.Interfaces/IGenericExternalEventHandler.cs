using System.Threading.Tasks;
using Autodesk.Revit.UI;

namespace Revit.Async.Interfaces;

internal interface IGenericExternalEventHandler<in TParameter, TResult> : IExternalEventHandler
{
	Task<TResult> Prepare(TParameter parameter);
}
