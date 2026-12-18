using Store_inventory_system.BLL.Exceptions;
using Store_inventory_system.BLL.Services;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.WinForms
{
    public partial class SuppliersForm : Form
    {
        private readonly IInventoryService _service = null!;

        // Designer only
        public SuppliersForm()
        {
            InitializeComponent();
        }

        public SuppliersForm(IInventoryService service) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            gridSuppliers.AutoGenerateColumns = false;
            LoadSuppliers();
        }

        private void LoadSuppliers(int? selectId = null)
        {
            var items = _service.GetAllSuppliers().ToList();
            gridSuppliers.DataSource = items;
            gridSuppliers.ClearSelection();

            if (selectId.HasValue)
            {
                foreach (DataGridViewRow row in gridSuppliers.Rows)
                {
                    if (row.DataBoundItem is Supplier s && s.Id == selectId.Value)
                    {
                        row.Selected = true;
                        gridSuppliers.CurrentCell = row.Cells[1];
                        break;
                    }
                }
            }

            lblStatus.Text = $"{items.Count} supplier{(items.Count == 1 ? "" : "s")}.";
        }

        private Supplier? GetSelectedSupplier(string? messageIfNone = null)
        {
            if (gridSuppliers.SelectedRows.Count > 0 && gridSuppliers.SelectedRows[0].DataBoundItem is Supplier supplier)
                return supplier;

            if (messageIfNone is not null)
                MessageBox.Show(messageIfNone, "Manage Suppliers", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private void gridSuppliers_SelectionChanged(object? sender, EventArgs e)
        {
            var selected = GetSelectedSupplier();
            if (selected is not null)
            {
                txtName.Text = selected.Name;
                txtContact.Text = selected.ContactName ?? string.Empty;
            }
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Run(() =>
            {
                var created = _service.AddSupplier(txtName.Text, txtContact.Text);
                LoadSuppliers(selectId: created.Id);
                lblStatus.Text = $"Added supplier '{created.Name}'.";
            });
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Run(() =>
            {
                var selected = GetSelectedSupplier("Select a supplier to update.");
                if (selected is null) return;

                var updated = _service.UpdateSupplier(selected.Id, txtName.Text, txtContact.Text);
                LoadSuppliers(selectId: updated.Id);
                lblStatus.Text = $"Updated supplier '{updated.Name}'.";
            });
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Run(() =>
            {
                var selected = GetSelectedSupplier("Select a supplier to delete.");
                if (selected is null) return;

                var confirm = MessageBox.Show(
                    $"Delete supplier '{selected.Name}'?",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (confirm != DialogResult.Yes) return;

                var deleted = _service.DeleteSupplier(selected.Id);
                txtName.Clear();
                txtContact.Clear();
                LoadSuppliers();
                lblStatus.Text = $"Deleted supplier '{deleted.Name}'.";
            });
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            gridSuppliers.ClearSelection();
            txtName.Clear();
            txtContact.Clear();
            txtName.Focus();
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
                MessageBox.Show("Unexpected error:\n\n" + ex.Message, "Manage Suppliers",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
