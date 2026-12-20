using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BimContour.Export.Domain.Metadata;

public class MetaModel
{
	[JsonIgnore]
	public List<MetaElement> MetaElements;

	[JsonIgnore]
	public byte[] Glb;

	[JsonIgnore]
	public byte[] GeometryData;

	public Guid Id { get; set; }

	public Guid ExternalModelId { get; set; }

	public Guid ExternalVersionId { get; set; }

	public string Name { get; set; }

	public string Sw { get; set; }

	public string ModelPath { get; set; }

	public Guid ModelId { get; set; }

	public Guid CompanyId { get; set; }

	public string Desc { get; set; }

	public DateTime Date { get; set; }

	public int TotalElementsCount { get; set; }

	public int ElementsCount { get; set; }

	public Guid DataProjectId { get; set; }

	public Guid DataProjectFolderId { get; set; }

	[JsonIgnore]
	public byte[] MetaElementsZip { get; set; }

	public List<MetaModelLevel> Levels { get; set; }

	public List<MetaModelGrid> Grids { get; set; }
}
