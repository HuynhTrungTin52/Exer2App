using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class SupplierBLL
    {
        private readonly DAL.SupplierDAL _supplierDAL;
        public SupplierBLL()
        {
            _supplierDAL = new DAL.SupplierDAL();
        }
        public List<DAL.Supplier> GetAllSuppliers()
        {
            return _supplierDAL.GetAllSuppliers();
        }

        public Supplier GetSupplierById(int id)
        {
            return _supplierDAL.GetSupplierById(id);
        }

        public void AddSupplier(Supplier supplier)
        {
            _supplierDAL.AddSupplier(supplier);
        }
    }
}
