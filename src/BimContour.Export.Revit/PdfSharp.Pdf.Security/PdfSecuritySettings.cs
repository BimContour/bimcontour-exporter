namespace PdfSharp.Pdf.Security;

internal sealed class PdfSecuritySettings
{
	private readonly PdfDocument _document;

	private bool _hasOwnerPermissions = true;

	public bool HasOwnerPermissions
	{
		internal get
		{
			return _hasOwnerPermissions;
		}
		set
		{
			_hasOwnerPermissions = value;
		}
	}

	public string UserPassword
	{
		set
		{
			SecurityHandler.UserPassword = value;
		}
	}

	public string OwnerPassword
	{
		set
		{
			SecurityHandler.OwnerPassword = value;
		}
	}

	public bool IsEncrypted => EffectiveSecurityHandler != null;

	public bool PermitPrint
	{
		get
		{
			return (SecurityHandler.Permissions & PdfUserAccessPermission.PermitPrint) != 0;
		}
		set
		{
			PdfUserAccessPermission permissions = SecurityHandler.Permissions;
			permissions = ((!value) ? (permissions & ~PdfUserAccessPermission.PermitPrint) : (permissions | PdfUserAccessPermission.PermitPrint));
			SecurityHandler.Permissions = permissions;
		}
	}

	public bool PermitModifyDocument
	{
		get
		{
			return (SecurityHandler.Permissions & PdfUserAccessPermission.PermitModifyDocument) != 0;
		}
		set
		{
			PdfUserAccessPermission permissions = SecurityHandler.Permissions;
			permissions = ((!value) ? (permissions & ~PdfUserAccessPermission.PermitModifyDocument) : (permissions | PdfUserAccessPermission.PermitModifyDocument));
			SecurityHandler.Permissions = permissions;
		}
	}

	public bool PermitExtractContent
	{
		get
		{
			return (SecurityHandler.Permissions & PdfUserAccessPermission.PermitExtractContent) != 0;
		}
		set
		{
			PdfUserAccessPermission permissions = SecurityHandler.Permissions;
			permissions = ((!value) ? (permissions & ~PdfUserAccessPermission.PermitExtractContent) : (permissions | PdfUserAccessPermission.PermitExtractContent));
			SecurityHandler.Permissions = permissions;
		}
	}

	public bool PermitAnnotations
	{
		get
		{
			return (SecurityHandler.Permissions & PdfUserAccessPermission.PermitAnnotations) != 0;
		}
		set
		{
			PdfUserAccessPermission permissions = SecurityHandler.Permissions;
			permissions = ((!value) ? (permissions & ~PdfUserAccessPermission.PermitAnnotations) : (permissions | PdfUserAccessPermission.PermitAnnotations));
			SecurityHandler.Permissions = permissions;
		}
	}

	public bool PermitFormsFill
	{
		get
		{
			return (SecurityHandler.Permissions & PdfUserAccessPermission.PermitFormsFill) != 0;
		}
		set
		{
			PdfUserAccessPermission permissions = SecurityHandler.Permissions;
			permissions = ((!value) ? (permissions & ~PdfUserAccessPermission.PermitFormsFill) : (permissions | PdfUserAccessPermission.PermitFormsFill));
			SecurityHandler.Permissions = permissions;
		}
	}

	public bool PermitAssembleDocument
	{
		get
		{
			return (SecurityHandler.Permissions & PdfUserAccessPermission.PermitAssembleDocument) != 0;
		}
		set
		{
			PdfUserAccessPermission permissions = SecurityHandler.Permissions;
			permissions = ((!value) ? (permissions & ~PdfUserAccessPermission.PermitAssembleDocument) : (permissions | PdfUserAccessPermission.PermitAssembleDocument));
			SecurityHandler.Permissions = permissions;
		}
	}

	public bool PermitFullQualityPrint
	{
		get
		{
			return (SecurityHandler.Permissions & PdfUserAccessPermission.PermitFullQualityPrint) != 0;
		}
		set
		{
			PdfUserAccessPermission permissions = SecurityHandler.Permissions;
			permissions = ((!value) ? (permissions & ~PdfUserAccessPermission.PermitFullQualityPrint) : (permissions | PdfUserAccessPermission.PermitFullQualityPrint));
			SecurityHandler.Permissions = permissions;
		}
	}

	internal PdfStandardSecurityHandler SecurityHandler => _document.Trailer.SecurityHandler;

	internal PdfStandardSecurityHandler? EffectiveSecurityHandler => _document.Trailer.EffectiveSecurityHandler;

	internal PdfSecuritySettings(PdfDocument document)
	{
		_document = document;
	}

	internal bool CanSave(ref string message)
	{
		PdfStandardSecurityHandler effectiveSecurityHandler = EffectiveSecurityHandler;
		if (effectiveSecurityHandler != null && string.IsNullOrEmpty(effectiveSecurityHandler.UserPassword) && string.IsNullOrEmpty(effectiveSecurityHandler.OwnerPassword))
		{
			message = PSSR.UserOrOwnerPasswordRequired;
			return false;
		}
		return true;
	}

	public static bool HasPermissionsOfRevision3OrHigherSetTo0(uint permission)
	{
		bool flag = (permission & 0x100) == 0;
		bool flag2 = (permission & 0x400) == 0;
		bool flag3 = (permission & 0x800) == 0;
		return flag | flag2 | flag3;
	}
}
