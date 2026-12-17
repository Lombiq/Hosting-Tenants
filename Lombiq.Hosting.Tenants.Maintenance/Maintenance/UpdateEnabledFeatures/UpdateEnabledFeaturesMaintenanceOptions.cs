namespace Lombiq.Hosting.Tenants.Maintenance.Maintenance.UpdateEnabledFeatures;

public class UpdateEnabledFeaturesMaintenanceOptions
{
    public bool IsEnabled { get; set; }
    public string? EnableFeatures { get; set; }
    public string? DisableFeatures { get; set; }
}
