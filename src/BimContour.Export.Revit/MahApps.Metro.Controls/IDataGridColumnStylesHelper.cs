using System.Windows.Controls;

namespace MahApps.Metro.Controls;

internal interface IDataGridColumnStylesHelper
{
	void Attach(DataGrid aDataGrid);

	void Detach();
}
