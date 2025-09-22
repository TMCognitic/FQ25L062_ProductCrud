using FQ25L062_ProductCrud.Dal.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_ProductCrud.Dal.Repositories
{
    public interface IProduitRepository
    {
        public IEnumerable<Produit> Get();
        public Produit? Get(int id);
        public bool Insert(Produit produit);
        public bool Update(Produit produit);
        public bool Delete(int id);

    }
}
