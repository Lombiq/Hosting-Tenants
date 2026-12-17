namespace Lombiq.Hosting.Tenants.EmailQuotaManagement.Models;

public class QuotaResult
{
    public required EmailQuota EmailQuota { get; set; }
    public bool IsOverQuota { get; set; }
}
