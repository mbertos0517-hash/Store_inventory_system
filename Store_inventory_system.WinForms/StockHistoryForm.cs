using Store_inventory_system.BLL.Services;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.WinForms
{
    /// <summary>
    /// Read-only window showing the stock movement log (newest first).
    /// The layout lives in StockHistoryForm.Designer.cs.
    /// </summary>
    public partial class StockHistoryForm : Form
    {
        private const int MaxRows = 500;

        private readonly IInventoryService _service = null!;
        private readonly Product? _product;
        private bool _starting = true;

        // Used by the Visual Studio Designer only.
        public StockHistoryForm()
        {
            InitializeComponent();
        }

        /// <param name="product">
        /// The product selected in the main window, or null to show every product.
        /// </param>
        public StockHistoryForm(IInventoryService service, Product? product) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _product = product;

            gridHistory.AutoGenerateColumns = false;
            colChange.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            if (product is null)
            {
                chkSelectedOnly.Visible = false;
            }
            else
            {
                chkSelectedOnly.Text = $"Only '{product.Name}'";
                chkSelectedOnly.Checked = true;
            }

            _starting = false;
            LoadHistory();
        }

        private void chkSelectedOnly_CheckedChanged(object? sender, EventArgs e)
        {
            if (!_starting) LoadHistory();
        }

        private void btnExportHistoryCsv_Click(object? sender, EventArgs e)
        {
            int? productId = _product is not null && chkSelectedOnly.Checked ? _product.Id : null;
            string suffix = productId.HasValue ? $"product_{productId.Value}" : "all";

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                Title = "Export Stock History",
                FileName = $"stock_history_{suffix}_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _service.ExportStockHistoryToCsv(sfd.FileName, productId);
                lblSummary.Text = $"Exported history to '{Path.GetFileName(sfd.FileName)}'.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not export stock history:\n\n" + ex.Message, "Store Inventory System",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHistory()
        {
            int? productId = _product is not null && chkSelectedOnly.Checked ? _product.Id : null;

            try
            {
                var transactions = _service.GetStockTransactions(productId, MaxRows);

                gridHistory.DataSource = transactions.Select(t => new HistoryRow
                {
                    When = t.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss"),
                    Product = t.ProductName,
                    Reason = t.Type.ToString(),
                    Change = t.QuantityChanged.ToString("+#,0;-#,0;0")
                }).ToList();

                // Green for stock added, red for stock removed.
                for (int i = 0; i < transactions.Count; i++)
                {
                    gridHistory.Rows[i].Cells[colChange.Index].Style.ForeColor =
                        transactions[i].QuantityChanged > 0 ? Color.FromArgb(21, 128, 61) : Color.FromArgb(180, 35, 24);
                }
                gridHistory.ClearSelection();

                lblSummary.Text = transactions.Count == MaxRows
                    ? $"Showing the latest {MaxRows} entries."
                    : $"{transactions.Count} entr{(transactions.Count == 1 ? "y" : "ies")}.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the stock history:\n\n" + ex.Message, "Store Inventory System",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // One display row for the grid (the columns in the Designer bind to these property names).
        private sealed class HistoryRow
        {
            public string When { get; set; } = string.Empty;
            public string Product { get; set; } = string.Empty;
            public string Reason { get; set; } = string.Empty;
            public string Change { get; set; } = string.Empty;
        }
    }
}
