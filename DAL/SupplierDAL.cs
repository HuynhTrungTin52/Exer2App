using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class SupplierDAL
    {
        private readonly Exer2DbContext _context;
        public SupplierDAL()
        {
            _context = new Exer2DbContext();
        }
        public List<Supplier> GetAllSuppliers()
        {
            return _context.Suppliers.ToList();
        }
        public Supplier GetSupplierById(int id)
        {
            return _context.Suppliers.FirstOrDefault(c => c.SupplierID == id);
        }
        public void AddSupplier(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            _context.SaveChanges();
        }
    }
}
