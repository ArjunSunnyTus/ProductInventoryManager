using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ProductInventoryManager.Models;
using ProductInventoryManager.Factory;
using ProductInventoryManager.Adapters;

namespace ProductInventoryManager
{
    public partial class Form1 : Form
    {
        private List<Product> _products = new List<Product>();

        public Form1()
        {
            InitializeComponent();
            InitializeControls();
        }

        private void InitializeControls()
        {
            cmbCategory.Items.AddRange(new[] { "Electronics", "Clothing", "Food" });
            cmbCategory.SelectedIndex = 0;

            // ⭐ ADD: event subscription for dynamic label
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

            // ⭐ ADD: Set initial label text
            UpdateSpecificAttributeLabel();

            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add("UniqueId", "Unique ID");
            dgvProducts.Columns.Add("Name", "Product Name");
            dgvProducts.Columns.Add("Category", "Category");
            dgvProducts.Columns.Add("Price", "Price");
            dgvProducts.Columns.Add("StockQuantity", "Stock Qty");
            dgvProducts.Columns.Add("Specific", "Specific Attribute");
        }

        // ⭐ ADD: ComboBox event handler
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSpecificAttributeLabel();
        }

        // ⭐ ADD: Dynamic label updater
        private void UpdateSpecificAttributeLabel()
        {
            string category = cmbCategory.SelectedItem?.ToString();

            switch (category)
            {
                case "Electronics":
                    lblSpecificAttribute.Text = "Warranty";
                    break;

                case "Clothing":
                    lblSpecificAttribute.Text = "Size";
                    break;

                case "Food":
                    lblSpecificAttribute.Text = "Expiry Date";
                    break;

                default:
                    lblSpecificAttribute.Text = "Specific Attribute";
                    break;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                string.IsNullOrWhiteSpace(txtUniqueId.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtStockQuantity.Text) ||
                string.IsNullOrWhiteSpace(lblSpecificAttribute.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text, out _))
            {
                MessageBox.Show("Price must be a valid number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtStockQuantity.Text, out _))
            {
                MessageBox.Show("Stock Quantity must be a valid integer.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void AddProductToGrid(Product p)
        {
            dgvProducts.Rows.Add(
                p.UniqueId,
                p.Name,
                p.Category,
                p.Price,
                p.StockQuantity,
                p.GetProductDetails());
        }

        private void RefreshGrid()
        {
            dgvProducts.Rows.Clear();
            foreach (var product in _products)
            {
                AddProductToGrid(product);
            }
        }

        private void ClearInputs()
        {
            txtProductName.Text = "";
            txtUniqueId.Text = "";
            txtPrice.Text = "";
            txtStockQuantity.Text = "";
            lblSpecificAttribute.Text = "";  // stays same
            cmbCategory.SelectedIndex = 0;
            UpdateSpecificAttributeLabel();  // ⭐ ensure correct label after reset
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            string category = cmbCategory.SelectedItem.ToString();
            string name = txtProductName.Text.Trim();
            string uniqueId = txtUniqueId.Text.Trim();
            decimal price = decimal.Parse(txtPrice.Text.Trim());
            int stockQty = int.Parse(txtStockQuantity.Text.Trim());
            string specific = lblSpecificAttribute.Text.Trim();

            if (_products.Exists(p => p.UniqueId == uniqueId))
            {
                MessageBox.Show("A product with this Unique ID already exists.",
                    "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Product product = ProductFactory.CreateProduct(
                category,
                uniqueId,
                name,
                price,
                stockQty,
                specific);

            _products.Add(product);
            AddProductToGrid(product);
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to update.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput())
                return;

            int rowIndex = dgvProducts.SelectedRows[0].Index;

            if (rowIndex < 0 || rowIndex >= _products.Count)
                return;

            var product = _products[rowIndex];

            product.Name = txtProductName.Text.Trim();
            product.UniqueId = txtUniqueId.Text.Trim();
            product.Price = decimal.Parse(txtPrice.Text.Trim());
            product.StockQuantity = int.Parse(txtStockQuantity.Text.Trim());
            product.Category = cmbCategory.SelectedItem.ToString();

            string specific = lblSpecificAttribute.Text.Trim();

            if (product is ElectronicsProduct elec)
            {
                elec.Warranty = specific;
            }
            else if (product is ClothingProduct c)
            {
                c.Size = specific;
            }
            else if (product is FoodProduct f)
            {
                DateTime expiry;
                if (DateTime.TryParse(specific, out expiry))
                {
                    f.ExpiryDate = expiry;
                }
            }

            RefreshGrid();
            ClearInputs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int rowIndex = dgvProducts.SelectedRows[0].Index;

            if (rowIndex < 0 || rowIndex >= _products.Count)
                return;

            var result = MessageBox.Show("Are you sure you want to delete this product?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _products.RemoveAt(rowIndex);
                RefreshGrid();
                ClearInputs();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProducts.Rows.Count)
                return;

            var row = dgvProducts.Rows[e.RowIndex];

            txtUniqueId.Text = row.Cells["UniqueId"].Value?.ToString();
            txtProductName.Text = row.Cells["Name"].Value?.ToString();
            cmbCategory.SelectedItem = row.Cells["Category"].Value?.ToString();
            txtPrice.Text = row.Cells["Price"].Value?.ToString();
            txtStockQuantity.Text = row.Cells["StockQuantity"].Value?.ToString();
            lblSpecificAttribute.Text = row.Cells["Specific"].Value?.ToString();
        }

        private void btnImportExternal_Click(object sender, EventArgs e)
        {
            ExternalItem external = new ExternalItem
            {
                Code = "EXT100",
                Title = "Imported Drone",
                Cost = 499.99,
                ExtraInfo = "1-year Import Warranty"
            };

            ExternalItemAdapter adapter = new ExternalItemAdapter(external);

            Product importedProduct = adapter.ConvertToProduct();

            _products.Add(importedProduct);
            AddProductToGrid(importedProduct);

            MessageBox.Show("External product imported using Adapter Pattern!");
        }
    }
}
