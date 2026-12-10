namespace Lombiq.Hosting.Tenants.Maintenance.Maintenance.ChangeUserSensitiveContent;

public class ChangeUserSensitiveContentMaintenanceOptions
{
    public bool IsEnabled { get; set; }
    public string TenantNames { get; set; } = string.Empty;
    public string EmailExcludePattern { get; set; } = ".+@(lombiq.com|example.com|test.com)$";
    public string TargetEmailDomainName { get; set; } = "test.com";
}
