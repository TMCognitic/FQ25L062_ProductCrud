using FQ25L062_ProductCrud.Bll.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FQ25L062_ProductCrud.Bll.Repositories
{
    public interface IProduitRepository
    {
        IEnumerable<Produit> Get();
        Produit? Get(int id);
        bool Insert(Produit produit);
        bool Update(int id, Produit produit);
        bool Delete(int id);
    }
}
