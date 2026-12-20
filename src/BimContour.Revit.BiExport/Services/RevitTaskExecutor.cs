using System;
using System.Collections.Generic;
using Nice3point.Revit.Toolkit.External;

namespace BimContour.Revit.BiExport.Services;

/// <summary>
///     Runs actions on the Revit main thread through a Toolkit external event. Document reads
///     started from the modeless WPF window execute in a valid Revit API context.
/// </summary>
public sealed class RevitTaskExecutor : IDisposable
{
    private readonly ExternalEvent _externalEvent;
    private readonly Queue<Action> _actions = new();
    private readonly object _lock = new();
    private bool _disposed;

    public RevitTaskExecutor()
    {
        _externalEvent = new ExternalEvent(DrainQueue);
    }

    public void Post(Action action)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));
        lock (_lock)
        {
            if (_disposed) return;
            _actions.Enqueue(action);
        }

        _externalEvent.Raise();
    }

    private void DrainQueue()
    {
        while (true)
        {
            Action? action;
            lock (_lock)
            {
                if (_actions.Count == 0) return;
                action = _actions.Dequeue();
            }

            action.Invoke();
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            if (_disposed) return;
            _disposed = true;
            _actions.Clear();
        }

    }
}
