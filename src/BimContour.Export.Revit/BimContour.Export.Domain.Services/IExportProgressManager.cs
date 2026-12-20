namespace BimContour.Export.Domain.Services;

public interface IExportProgressManager
{
	bool IsActive { get; set; }

	bool IsCanceled { get; set; }

	void Start(int total, string message, string fileName);

	void Update(int count);

	void Reset(int total, string message);

	void Stop();
}
