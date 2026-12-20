namespace Volo.Abp.Security.Claims;

internal static class AbpClaimTypes
{
	public static string UserName { get; set; } = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";

	public static string Name { get; set; } = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/givenname";

	public static string SurName { get; set; } = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/surname";

	public static string UserId { get; set; } = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier";

	public static string Role { get; set; } = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";

	public static string Email { get; set; } = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress";

	public static string EmailVerified { get; set; } = "email_verified";

	public static string PhoneNumber { get; set; } = "phone_number";

	public static string PhoneNumberVerified { get; set; } = "phone_number_verified";

	public static string TenantId { get; set; } = "tenantid";

	public static string EditionId { get; set; } = "editionid";

	public static string ClientId { get; set; } = "client_id";

	public static string ImpersonatorTenantId { get; set; } = "impersonator_tenantid";

	public static string ImpersonatorUserId { get; set; } = "impersonator_userid";

	public static string ImpersonatorTenantName { get; set; } = "impersonator_tenantname";

	public static string ImpersonatorUserName { get; set; } = "impersonator_username";

	public static string Picture { get; set; } = "picture";

	public static string RememberMe { get; set; } = "remember_me";

	public static string SessionId { get; set; } = "session_id";
}
