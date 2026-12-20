using System.Windows.Data;

namespace BimContour.Export.Revit.Localization;

public class BindingLocalizationListener : BaseLocalizationListener
{
	private BindingExpressionBase BindingExpression { get; set; }

	public void SetBinding(BindingExpressionBase bindingExpression)
	{
		BindingExpression = bindingExpression;
	}

	protected override void OnCultureChanged()
	{
		try
		{
			BindingExpression?.UpdateTarget();
		}
		catch
		{
		}
	}
}
