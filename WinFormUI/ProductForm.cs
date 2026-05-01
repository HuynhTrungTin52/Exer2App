using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DAL;
using BLL;

namespace WinFormUI
{
    public partial class ProductForm : Form
    {
        private readonly ProductsBLL _productService;
        public ProductForm()
        {
            InitializeComponent();
            _productService = new ProductsBLL();
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadingProducts();
        }

        private void LoadingProducts()
        {
            var products = _productService.GetAllProducts();
            ProductDataView.DataSource = products;
        }

        private void btnGetCustomer_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtProductID.Text, out int productId))
            {
                var product = _productService.GetProductById(productId);
                if (product != null)
                {
                    txtName.Text = product.ProductName;
                    txtSupID.Text = product.SupplierID.ToString();
                    txtPrice.Text = product.Price.ToString();
                }
                else
                {
                    MessageBox.Show("Product not found!");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid Product ID!");
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {

            var product = new Product
            {
                ProductName = txtName.Text,
                SupplierID = int.TryParse(txtSupID.Text, out int supId) ? supId : 1,
                Price = decimal.TryParse(txtPrice.Text, out decimal price) ? price : 0
            };
            try
            {
                _productService.AddProduct(product);
                MessageBox.Show("Product added successfully!");
                LoadingProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding product: {ex.Message}");
            }
        }
    }
}
