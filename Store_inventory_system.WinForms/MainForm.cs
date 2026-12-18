using Store_inventory_system.BLL.Exceptions;
using Store_inventory_system.BLL.Services;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.WinForms
{
    public partial class MainForm : Form
    {
        private readonly IInventoryService _service = null!;
        private readonly IAuthService _authService = null!;
        private readonly User? _currentUser;

        private static readonly Color OutOfStockColor = Color.FromArgb(255, 199, 199);
        private static readonly Color OutOfStockSelectedColor = Color.FromArgb(255, 168, 168);
        private static readonly Color LowStockColor = Color.FromArgb(255, 243, 176);
        private static readonly Color LowStockSelectedColor = Color.FromArgb(255, 228, 110);

        private bool _loading;
        private bool _expiringOnly;
        private Dictionary<int, string> _categoryNames = new();
        private Dictionary<int, string> _supplierNames = new();
        public bool IsLoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(IInventoryService service, IAuthService authService, User? currentUser = null) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            _authService = authService ?? throw new ArgumentNullException(nameof(authService));
            _currentUser = currentUser;

            ApplyRolePermissions();

            gridProducts.AutoGenerateColumns = false;
            foreach (var column in new[] { colPrice, colStock, colReorder })
                column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            cboReason.SelectedIndex = 0;

            LoadLookups();
            RefreshGrid();
        }

        private void ApplyRolePermissions()
        {
            if (_currentUser is null) return;

            Text = $"Store Inventory System ({_currentUser.Username} - {_currentUser.Role})";
            bool isAdmin = _currentUser.Role == UserRole.Admin;

            btnUsers.Visible = isAdmin;
            btnCategories.Visible = isAdmin;
            btnSuppliers.Visible = isAdmin;
            btnDelete.Enabled = isAdmin;
            btnExportCsv.Enabled = isAdmin;
            btnAdd.Enabled = isAdmin;
            btnUpdate.Enabled = isAdmin;
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var answer = MessageBox.Show(
                "Log out and return to the login screen?",
                "Confirm logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            IsLoggedOut = true;
            try { _service.SaveChanges(); } catch { }
            Close();
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            if (!_authService.IsAdmin)
            {
                MessageBox.Show("Only Admin users can manage accounts.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var usersForm = new UsersForm(_authService);
            usersForm.ShowDialog(this);
        }

        private void btnCategories_Click(object? sender, EventArgs e)
        {
            if (!_authService.IsAdmin)
            {
                MessageBox.Show("Only Admin users can manage categories.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new CategoriesForm(_service);
            form.ShowDialog(this);
            LoadLookups();
            RefreshGrid();
        }

        private void btnSuppliers_Click(object? sender, EventArgs e)
        {
            if (!_authService.IsAdmin)
            {
                MessageBox.Show("Only Admin users can manage suppliers.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new SuppliersForm(_service);
            form.ShowDialog(this);
            LoadLookups();
            RefreshGrid();
        }

        private void btnAdd_Click(object? sender, EventArgs e) => Run(AddProduct);
        private void btnUpdate_Click(object? sender, EventArgs e) => Run(UpdateProduct);
        private void btnClear_Click(object? sender, EventArgs e) => ClearDetails();
        private void btnDelete_Click(object? sender, EventArgs e) => Run(DeleteProduct);
        private void btnStockIn_Click(object? sender, EventArgs e) => Run(() => ChangeStock(isStockIn: true));
        private void btnStockOut_Click(object? sender, EventArgs e) => Run(() => ChangeStock(isStockIn: false));

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            _expiringOnly = false;
            txtSearch.Clear();
            RefreshGrid();
        }

        private void btnExpiringSoon_Click(object? sender, EventArgs e)
        {
            _expiringOnly = true;
            RefreshGrid();
        }

        private void btnHistory_Click(object? sender, EventArgs e) => Run(ShowStockHistory);
        private void btnExportCsv_Click(object? sender, EventArgs e) => Run(ExportProductsCsv);

        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            using var dashboard = new DashboardForm(_service);
            dashboard.ShowDialog(this);
        }

        private void chkLowOnly_CheckedChanged(object? sender, EventArgs e) => RefreshGrid();

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            if (!_loading) RefreshGrid();
        }

        private void cmbFilterCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_loading) RefreshGrid();
        }

        private void cmbFilterSupplier_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_loading) RefreshGrid();
        }

        private void gridProducts_SelectionChanged(object? sender, EventArgs e) => FillDetailsFromSelection();
        private void gridProducts_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e) => HighlightRows();

        private void gridProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || gridProducts.Rows[e.RowIndex].DataBoundItem is not Product p)
                return;

            var col = gridProducts.Columns[e.ColumnIndex];
            if (col == colCategory)
            {
                e.Value = p.CategoryId.HasValue && _categoryNames.TryGetValue(p.CategoryId.Value, out var catName)
                    ? catName
                    : "—";
                e.FormattingApplied = true;
            }
            else if (col == colSupplier)
            {
                e.Value = p.SupplierId.HasValue && _supplierNames.TryGetValue(p.SupplierId.Value, out var supName)
                    ? supName
                    : "—";
                e.FormattingApplied = true;
            }
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            try { _service.SaveChanges(); } catch { }
        }

        private void AddProduct()
        {
            var product = _service.AddProduct(
                txtName.Text, numPrice.Value, (int)numStock.Value, (int)numReorder.Value,
                GetComboId(cmbCategory), GetComboId(cmbSupplier), GetExpiration());

            RefreshGrid(selectId: product.Id);
            SetStatus($"Added '{product.Name}' (id {product.Id}).");
        }

        private void UpdateProduct()
        {
            var selected = GetSelectedProduct("Select a product in the list to update.");
            if (selected is null) return;

            var updated = _service.UpdateProduct(
                selected.Id, txtName.Text, numPrice.Value,
                GetComboId(cmbCategory), GetComboId(cmbSupplier), GetExpiration());

            RefreshGrid(selectId: updated.Id);
            SetStatus("Product successfully changed.");
        }

        private void DeleteProduct()
        {
            var selected = GetSelectedProduct("Select a product in the list to delete.");
            if (selected is null) return;

            var answer = MessageBox.Show(
                $"Delete '{selected.Name}' (stock: {selected.StockQuantity})?\n\nThis cannot be undone.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (answer != DialogResult.Yes) return;

            var deleted = _service.DeleteProduct(selected.Id);

            ClearDetails();
            RefreshGrid();
            SetStatus($"Deleted '{deleted.Name}'.");
        }

        private void ChangeStock(bool isStockIn)
        {
            var selected = GetSelectedProduct("Select a product in the list first.");
            if (selected is null) return;

            int quantity = (int)numQuantity.Value;
            var reason = GetSelectedReason(isStockIn);
            var updated = isStockIn
                ? _service.StockIn(selected.Id, quantity, reason)
                : _service.StockOut(selected.Id, quantity, reason);

            RefreshGrid(selectId: updated.Id);
            SetStatus($"{(isStockIn ? "Added" : "Removed")} {quantity} ({reason}). '{updated.Name}' now has {updated.StockQuantity} in stock.");

            if (updated.StockQuantity <= updated.ReorderLevel)
                SetStatus(lblStatus.Text + " Low stock - time to reorder!");
        }

        private void ExportProductsCsv()
        {
            bool lowStockOnly = chkLowOnly.Checked;
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv",
                Title = lowStockOnly ? "Export Low-Stock Products" : "Export All Products",
                FileName = lowStockOnly
                    ? $"low_stock_products_{DateTime.Now:yyyyMMdd}.csv"
                    : $"inventory_products_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            _service.ExportProductsToCsv(sfd.FileName, lowStockOnly);
            SetStatus($"Exported {(lowStockOnly ? "low-stock " : "")}products to '{Path.GetFileName(sfd.FileName)}'.");
        }

        private StockTransactionType GetSelectedReason(bool isStockIn) => cboReason.SelectedIndex switch
        {
            1 => StockTransactionType.Return,
            2 => StockTransactionType.Adjustment,
            _ => isStockIn ? StockTransactionType.Restock : StockTransactionType.Sale
        };

        private void ShowStockHistory()
        {
            using var form = new StockHistoryForm(_service, GetSelectedProduct(null));
            form.ShowDialog(this);
        }

        private void Run(Action action)
        {
            try
            {
                action();
            }
            catch (InventoryException ex)
            {
                MessageBox.Show(ex.Message, "Cannot complete action", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error:\n\n" + ex.Message, "Store Inventory System",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLookups()
        {
            _loading = true;
            try
            {
                var categories = _service.GetAllCategories().Select(c => new KeyValuePair<int, string>(c.Id, c.Name)).ToList();
                var suppliers = _service.GetAllSuppliers().Select(s => new KeyValuePair<int, string>(s.Id, s.Name)).ToList();

                _categoryNames = categories.ToDictionary(c => c.Key, c => c.Value);
                _supplierNames = suppliers.ToDictionary(s => s.Key, s => s.Value);

                BindCombo(cmbCategory, categories, includeAll: false);
                BindCombo(cmbSupplier, suppliers, includeAll: false);
                BindCombo(cmbFilterCategory, categories, includeAll: true);
                BindCombo(cmbFilterSupplier, suppliers, includeAll: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load categories and suppliers:\n\n" + ex.Message, "Store Inventory System",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _loading = false;
            }
        }

        private static void BindCombo(ComboBox combo, List<KeyValuePair<int, string>> source, bool includeAll)
        {
            var items = new List<KeyValuePair<int, string>>();
            if (includeAll) items.Add(new KeyValuePair<int, string>(0, "All"));
            items.AddRange(source);

            combo.DisplayMember = "Value";
            combo.ValueMember = "Key";
            combo.DataSource = items;
            combo.SelectedIndex = items.Count > 0 ? 0 : -1;
        }

        private static int? GetComboId(ComboBox combo) =>
            combo.SelectedValue is int id && id > 0 ? id : null;

        private static void SelectComboId(ComboBox combo, int? id)
        {
            if (id.HasValue)
                combo.SelectedValue = id.Value;
            else
                combo.SelectedIndex = -1;
        }

        private DateTime? GetExpiration() => dtpExpiration.Checked ? dtpExpiration.Value : (DateTime?)null;

        private void RefreshGrid(int? selectId = null)
        {
            int? keepId = selectId ?? GetSelectedProduct(null)?.Id;

            _loading = true;
            try
            {
                IEnumerable<Product> source = chkLowOnly.Checked
                    ? _service.GetLowStockProducts()
                    : _expiringOnly
                        ? _service.GetProductsExpiringSoon()
                        : _service.GetAllProducts();

                int? categoryId = GetComboId(cmbFilterCategory);
                int? supplierId = GetComboId(cmbFilterSupplier);
                string search = txtSearch.Text.Trim();

                if (categoryId.HasValue)
                    source = source.Where(p => p.CategoryId == categoryId.Value);
                if (supplierId.HasValue)
                    source = source.Where(p => p.SupplierId == supplierId.Value);
                if (!string.IsNullOrEmpty(search))
                    source = source.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));

                var products = source.ToList();

                gridProducts.DataSource = products;
                gridProducts.ClearSelection();

                if (keepId.HasValue)
                {
                    foreach (DataGridViewRow row in gridProducts.Rows)
                    {
                        if (row.DataBoundItem is Product p && p.Id == keepId.Value)
                        {
                            row.Selected = true;
                            gridProducts.CurrentCell = row.Cells[1];
                            break;
                        }
                    }
                }

                int outOfStock = products.Count(p => p.StockQuantity == 0);
                int low = products.Count(p => p.StockQuantity > 0 && p.StockQuantity <= p.ReorderLevel);

                SetStatus(chkLowOnly.Checked
                    ? $"{products.Count} product(s) at or below their reorder level."
                    : _expiringOnly
                        ? $"{products.Count} product(s) expiring in the next 7 to 30 days."
                        : $"{products.Count} product(s). {outOfStock} out of stock, {low} low on stock.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load products:\n\n" + ex.Message, "Store Inventory System",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _loading = false;
            }

            FillDetailsFromSelection();
        }

        private void HighlightRows()
        {
            var today = DateTime.Today;

            foreach (DataGridViewRow row in gridProducts.Rows)
            {
                var back = Color.Empty;
                var selectedBack = Color.Empty;

                if (row.DataBoundItem is Product p)
                {
                    bool expired = p.ExpirationDate.HasValue && p.ExpirationDate.Value.Date < today;
                    bool expiringSoon = p.ExpirationDate.HasValue && !expired && p.ExpirationDate.Value.Date <= today.AddDays(7);

                    if (expired || p.StockQuantity == 0)
                    {
                        back = OutOfStockColor;
                        selectedBack = OutOfStockSelectedColor;
                    }
                    else if (expiringSoon || p.StockQuantity <= p.ReorderLevel)
                    {
                        back = LowStockColor;
                        selectedBack = LowStockSelectedColor;
                    }
                }

                row.DefaultCellStyle.BackColor = back;
                row.DefaultCellStyle.SelectionBackColor = selectedBack;
            }
        }

        private Product? GetSelectedProduct(string? messageIfNone)
        {
            if (gridProducts.SelectedRows.Count > 0 && gridProducts.SelectedRows[0].DataBoundItem is Product product)
                return product;

            if (messageIfNone is not null)
                MessageBox.Show(messageIfNone, "Store Inventory System", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private void FillDetailsFromSelection()
        {
            if (_loading) return;

            var selected = GetSelectedProduct(null);
            if (selected is null) return;

            txtName.Text = selected.Name;
            numPrice.Value = Math.Min(selected.Price, numPrice.Maximum);
            numStock.Value = Math.Min(selected.StockQuantity, (int)numStock.Maximum);
            numReorder.Value = Math.Min(selected.ReorderLevel, (int)numReorder.Maximum);

            SelectComboId(cmbCategory, selected.CategoryId);
            SelectComboId(cmbSupplier, selected.SupplierId);

            if (selected.ExpirationDate.HasValue)
            {
                dtpExpiration.Value = selected.ExpirationDate.Value;
                dtpExpiration.Checked = true;
            }
            else
            {
                dtpExpiration.Checked = false;
            }
        }

        private void ClearDetails()
        {
            gridProducts.ClearSelection();
            txtName.Clear();
            numPrice.Value = 0;
            numStock.Value = 0;
            numReorder.Value = 10;
            cmbCategory.SelectedIndex = cmbCategory.Items.Count > 0 ? 0 : -1;
            cmbSupplier.SelectedIndex = cmbSupplier.Items.Count > 0 ? 0 : -1;
            dtpExpiration.Checked = false;
            txtName.Focus();
        }

        private void SetStatus(string text) => lblStatus.Text = text;
    }
}
