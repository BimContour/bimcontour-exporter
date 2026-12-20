namespace BimContourCore.Domain.Shared.Enums;

internal enum CompanyLicenseType
{
	Test = 2,
	PilotProject = Test,
	Implementation = Test,
	Basic = Test,
	Standard = 5,
	Business = 15,
	Unlim = 2147483646,
	OnPremise = int.MaxValue
}
