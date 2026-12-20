using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Autodesk.Revit.DB;

namespace BimContour.Export.Revit.Models;

public sealed class ExportElement
{
	public enum Casing : uint
	{
		Upper = 0u,
		Lower = 8224u
	}

	public string Id { get; private set; }

	public Element Element { get; private set; }

	public RevitLinkInstance RevitLinkInstance { get; }

	public bool IsLinkElement { get; }

	public Document Document { get; }

	public bool IsIFCElement { get; private set; }

	public ExportElement(Element element, RevitLinkInstance revitLinkInstance = null)
	{
		RevitLinkInstance = revitLinkInstance;
		IsLinkElement = revitLinkInstance != null;
		SetElement(element);
		Id = GenerateId(element, revitLinkInstance);
		Document = element.Document;
		if (!SettingsStorage.Instance.Export.ExportIFCMaterialsAreaAndVolume)
		{
			if (new ElementIsElementTypeFilter().PassesFilter(element))
			{
				IsIFCElement = ParseIFCElementType(element);
			}
			else
			{
				IsIFCElement = ParseIFCElement(element);
			}
		}
	}

	public static string GenerateId(Element element, RevitLinkInstance revitLinkInstance = null)
	{
		if (revitLinkInstance == null)
		{
			return ComputeSha256Hash(element.UniqueId);
		}
		return ComputeSha256Hash(element.UniqueId + revitLinkInstance.UniqueId);
	}

	private void SetElement(Element element)
	{
		if (element == null)
		{
			throw new NullReferenceException();
		}
		if (IsLinkElement)
		{
			if ((RevitLinkInstance.GetLinkDocument() ?? throw new NullReferenceException()).PathName != element.Document.PathName)
			{
				throw new ArgumentException();
			}
			Element = element;
		}
		else
		{
			Element = element;
		}
	}

	private void SetId()
	{
		if (IsLinkElement)
		{
			string rawData = Element.UniqueId + RevitLinkInstance.UniqueId;
			Id = ComputeSha256Hash(rawData);
		}
		else
		{
			Id = ComputeSha256Hash(Element.UniqueId);
		}
	}

	private bool ParseIFCElementType(Element element)
	{
		WallType wallType = element as WallType;
		if (wallType == null)
		{
			FamilySymbol familySymbol = element as FamilySymbol;
			if (familySymbol == null)
			{
				FloorType floorType = element as FloorType;
				if (floorType != null)
				{
					Floor floor = new FilteredElementCollector(element.Document).OfClass(typeof(Floor)).Cast<Floor>().FirstOrDefault((Floor f) => f.FloorType.Name == floorType.Name);
					if (floor != null)
					{
						return ParseIFCElement(floor);
					}
					return false;
				}
				return false;
			}
			FamilyInstance familyInstance = new FilteredElementCollector(element.Document).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>().FirstOrDefault((FamilyInstance fi) => fi.Symbol.Name == familySymbol.Name);
			if (familyInstance != null)
			{
				return ParseIFCElement(familyInstance);
			}
			return false;
		}
		Wall wall = new FilteredElementCollector(element.Document).OfClass(typeof(Wall)).Cast<Wall>().FirstOrDefault((Wall w) => w.WallType.Name == wallType.Name);
		if (wall != null)
		{
			return ParseIFCElement(wall);
		}
		return false;
	}

	private bool ParseIFCElement(Element element)
	{
		if (element.get_Parameter(BuiltInParameter.IFC_GUID) != null || element.get_Parameter(BuiltInParameter.IFC_TYPE_GUID) != null || element.get_Parameter(BuiltInParameter.IFC_ORGANIZATION) != null || element.get_Parameter(BuiltInParameter.IFC_APPLICATION_VERSION) != null || element.get_Parameter(BuiltInParameter.IFC_APPLICATION_NAME) != null || element.get_Parameter(BuiltInParameter.IFC_SITE_GUID) != null || element.get_Parameter(BuiltInParameter.IFC_BUILDING_GUID) != null || element.get_Parameter(BuiltInParameter.IFC_PROJECT_GUID) != null)
		{
			return true;
		}
		return false;
	}

	private static string ComputeSha256Hash(string rawData)
	{
		using SHA256 sHA = SHA256.Create();
		return ToHexString(sHA.ComputeHash(Encoding.UTF8.GetBytes(rawData)), Casing.Lower);
	}

	private static string ToHexString(ReadOnlySpan<byte> bytes, Casing casing = Casing.Upper)
	{
		Span<char> span = MemoryExtensions.AsSpan(new char[bytes.Length * 2]);
		int num = 0;
		ReadOnlySpan<byte> readOnlySpan = bytes;
		for (int i = 0; i < readOnlySpan.Length; i++)
		{
			ToCharsBuffer(readOnlySpan[i], span, num, casing);
			num += 2;
		}
		return span.ToString();
	}

	private static void ToCharsBuffer(byte value, Span<char> buffer, int startingIndex = 0, Casing casing = Casing.Upper)
	{
		uint num = (uint)(((value & 0xF0) << 4) + (value & 0xF) - 35209);
		uint num2 = ((((0 - num) & 0x7070) >> 4) + num + 47545) | (uint)casing;
		buffer[startingIndex + 1] = (char)(num2 & 0xFF);
		buffer[startingIndex] = (char)(num2 >> 8);
	}
}
