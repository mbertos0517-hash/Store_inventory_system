using Store_inventory_system.BLL.Exceptions;
using Store_inventory_system.BLL.Services;
using Store_inventory_system.DLL.Models;

namespace Store_inventory_system.WinForms
{
    public partial class CategoriesForm : Form
    {
        private readonly IInventoryService _service = null!;

        // Designer only
        public CategoriesForm()
        {
            InitializeComponent();
        }

        public CategoriesForm(IInventoryService service) : this()
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
            gridCategories.AutoGenerateColumns = false;
            LoadCategories();
        }

        private void LoadCategories(int? selectId = null)
        {
            var items = _service.GetAllCategories().ToList();
            gridCategories.DataSource = items;
            gridCategories.ClearSelection();

            if (selectId.HasValue)
            {
                foreach (DataGridViewRow row in gridCategories.Rows)
                {
                    if (row.DataBoundItem is Category c && c.Id == selectId.Value)
                    {
                        row.Selected = true;
                        gridCategories.CurrentCell = row.Cells[1];
                        break;
                    }
                }
            }

            lblStatus.Text = $"{items.Count} categor{(items.Count == 1 ? "y" : "ies")}.";
        }

        private Category? GetSelectedCategory(string? messageIfNone = null)
        {
            if (gridCategories.SelectedRows.Count > 0 && gridCategories.SelectedRows[0].DataBoundItem is Category category)
                return category;

            if (messageIfNone is not null)
                MessageBox.Show(messageIfNone, "Manage Categories", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private void gridCategories_SelectionChanged(object? sender, EventArgs e)
        {
            var selected = GetSelectedCategory();
            if (selected is not null)
                txtName.Text = selected.Name;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Run(() =>
            {
                var created = _service.AddCategory(txtName.Text);
                LoadCategories(selectId: created.Id);
                lblStatus.Text = $"Added category '{created.Name}'.";
            });
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            Run(() =>
            {
                var selected = GetSelectedCategory("Select a category to update.");
                if (selected is null) return;

                var updated = _service.UpdateCategory(selected.Id, txtName.Text);
                LoadCategories(selectId: updated.Id);
                lblStatus.Text = $"Updated category '{updated.Name}'.";
            });
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            Run(() =>
            {
                var selected = GetSelectedCategory("Select a category to delete.");
                if (selected is null) return;

                var confirm = MessageBox.Show(
                    $"Delete category '{selected.Name}'?",
                    "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (confirm != DialogResult.Yes) return;

                var deleted = _service.DeleteCategory(selected.Id);
                txtName.Clear();
                LoadCategories();
                lblStatus.Text = $"Deleted category '{deleted.Name}'.";
            });
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            gridCategories.ClearSelection();
            txtName.Clear();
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
                MessageBox.Show("Unexpected error:\n\n" + ex.Message, "Manage Categories",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
