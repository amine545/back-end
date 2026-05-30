namespace UserManagementAPI.Configuration;

public class AuthenticationSettings
{
    public const string SectionName = "Authentication";

    public string ApiToken { get; set; } = string.Empty;
}
