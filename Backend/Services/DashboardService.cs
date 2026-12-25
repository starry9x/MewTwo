namespace Koda.Services;

public class DashboardService
{
    public event Action? Changed;

     public int OpenPOs { get; private set; } = 12;
    public int PendingApprovals { get; private set; } = 4;
    public int LowStockItems { get; private set; } = 7;
    public int PlansThisWeek { get; private set; } = 3;
    public DateTime LastUpdated { get; private set; } = DateTime.Now;

     public void NotifyChanged()
    {
        LastUpdated = DateTime.Now;
        Changed?.Invoke();
    }
}

