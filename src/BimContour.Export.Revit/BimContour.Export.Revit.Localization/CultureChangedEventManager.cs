using System;
using System.Windows;

namespace BimContour.Export.Revit.Localization;

public class CultureChangedEventManager : WeakEventManager
{
	private static CultureChangedEventManager CurrentManager
	{
		get
		{
			Type typeFromHandle = typeof(CultureChangedEventManager);
			CultureChangedEventManager cultureChangedEventManager = (CultureChangedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
			if (cultureChangedEventManager == null)
			{
				cultureChangedEventManager = new CultureChangedEventManager();
				WeakEventManager.SetCurrentManager(typeFromHandle, cultureChangedEventManager);
			}
			return cultureChangedEventManager;
		}
	}

	public static void AddListener(LocalizationManager source, IWeakEventListener listener)
	{
		CurrentManager.ProtectedAddListener(source, listener);
	}

	public static void RemoveListener(LocalizationManager source, IWeakEventListener listener)
	{
		CurrentManager.ProtectedRemoveListener(source, listener);
	}

	private void OnCultureChanged(object sender, EventArgs e)
	{
		DeliverEvent(sender, e);
	}

	protected override void StartListening(object source)
	{
		((LocalizationManager)source).CultureChanged += OnCultureChanged;
	}

	protected override void StopListening(object source)
	{
		((LocalizationManager)source).CultureChanged -= OnCultureChanged;
	}
}
