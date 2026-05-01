using BLL;
using DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
namespace WinFormUI
{
    public partial class SupplierForm : Form
    {
        private readonly SupplierBLL _supplierService;
        public SupplierForm()
        {
            InitializeComponent();
            _supplierService = new SupplierBLL();
        }

        private void SupplierForm_Load(object sender, EventArgs e)
        {
            LoadSupplies();
        }

        private void LoadSupplies()
        {
            var supplies = _supplierService.GetAllSuppliers();
            SupplierDataView.DataSource = supplies;
        }

        private void btnGetSupplier_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtSupID.Text, out int customerId))
            {
                var supplier = _supplierService.GetSupplierById(customerId);
                if (supplier != null)
                {
                    txtSupName.Text = supplier.SupplierName;
                    txtConName.Text = supplier.ContactName;
                    txtCountry.Text = supplier.Country;
                }
                else
                {
                    MessageBox.Show("Customer not found!");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid Customer ID!");
            }
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            var supplier = new Supplier
            {
                SupplierName = txtSupName.Text,
                ContactName = txtConName.Text,
                Country = txtCountry.Text
            };
            _supplierService.AddSupplier(supplier);
            LoadSupplies();
            MessageBox.Show("Supplier added successfully!");
        }
    }
}
