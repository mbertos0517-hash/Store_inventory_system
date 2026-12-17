using Store_inventory_system.BLL.Services;

namespace Store_inventory_system.WinForms
{
    public partial class DashboardForm : Form
    {
        private readonly IInventoryService _service = null!;

        // Used by Visual Studio Designer only.
        public DashboardForm()
        {
            InitializeComponent();
        }

        public DashboardForm(IInventoryService service) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            LoadSummary();
        }

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadSummary();

        private void LoadSummary()
        {
            try
            {
                var summary = _service.GetInventorySummary();
                lblTotalProductsVal.Text = summary.TotalProducts.ToString("N0");
                lblTotalUnitsVal.Text = summary.TotalUnitsInStock.ToString("N0");
                lblTotalValueVal.Text = "₱" + summary.TotalInventoryValue.ToString("N2");
                lblLowStockVal.Text = summary.LowStockCount.ToString("N0");
                lblOutOfStockVal.Text = summary.OutOfStockCount.ToString("N0");
                lblExpiringVal.Text = summary.ExpiringSoonCount.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load inventory summary:\n\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
