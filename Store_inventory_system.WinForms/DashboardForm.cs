using Store_inventory_system.BLL.Services;

namespace Store_inventory_system.WinForms
{
    public partial class DashboardForm : Form
    {
        private readonly IInventoryService _service = null!;
        private readonly ICurrencyService _currencyService = new FrankfurterCurrencyService();
        private decimal _totalInventoryValuePhp;

        // Used by Visual Studio Designer only.
        public DashboardForm()
        {
            InitializeComponent();
        }

        public DashboardForm(IInventoryService service) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            cmbCurrency.SelectedIndex = 0; // Default to PHP
            LoadSummary();
        }

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadSummary();

        private async void cmbCurrency_SelectedIndexChanged(object? sender, EventArgs e)
        {
            await UpdateConvertedValueAsync();
        }

        private async void LoadSummary()
        {
            try
            {
                var summary = _service.GetInventorySummary();
                _totalInventoryValuePhp = summary.TotalInventoryValue;

                lblTotalProductsVal.Text = summary.TotalProducts.ToString("N0");
                lblTotalUnitsVal.Text = summary.TotalUnitsInStock.ToString("N0");
                lblLowStockVal.Text = summary.LowStockCount.ToString("N0");
                lblOutOfStockVal.Text = summary.OutOfStockCount.ToString("N0");
                lblExpiringVal.Text = summary.ExpiringSoonCount.ToString("N0");

                await UpdateConvertedValueAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load inventory summary:\n\n" + ex.Message,
                    "Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task UpdateConvertedValueAsync()
        {
            string targetCurrency = cmbCurrency.SelectedItem?.ToString() ?? "PHP";

            if (targetCurrency == "PHP")
            {
                lblTotalValueVal.Text = "₱" + _totalInventoryValuePhp.ToString("N2");
                lblExchangeNote.Text = "Base currency: PHP";
                return;
            }

            string symbol = targetCurrency switch
            {
                "USD" => "$",
                "EUR" => "€",
                "JPY" => "¥",
                "GBP" => "£",
                _ => targetCurrency + " "
            };

            try
            {
                lblExchangeNote.Text = $"Fetching {targetCurrency} rate...";
                var rate = await _currencyService.GetRateAsync("PHP", targetCurrency);
                decimal converted = Math.Round(_totalInventoryValuePhp * rate.Rate, 2);

                lblTotalValueVal.Text = symbol + converted.ToString("N2");
                lblExchangeNote.Text = $"1 PHP = {rate.Rate:N4} {targetCurrency} ({rate.Date})";
            }
            catch (Exception ex)
            {
                lblTotalValueVal.Text = "₱" + _totalInventoryValuePhp.ToString("N2");
                lblExchangeNote.Text = "Rate unavailable (showing PHP)";
                MessageBox.Show("Could not fetch exchange rate:\n\n" + ex.Message,
                    "Currency Conversion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
