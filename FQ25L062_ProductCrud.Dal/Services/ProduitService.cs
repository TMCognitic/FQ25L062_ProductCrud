using FQ25L062_ProductCrud.Dal.Entities;
using FQ25L062_ProductCrud.Dal.Repositories;

namespace FQ25L062_ProductCrud.Dal.Services
{
    public class ProduitService : IProduitRepository
    {
        private readonly IList<Produit> _items;

        public ProduitService(IList<Produit> items)
        {
            _items = items;
        }

        public IEnumerable<Produit> Get()
        {
            return _items;
        }

        public Produit? Get(int id)
        {
            return _items.Where(i => i.Id == id).SingleOrDefault();
        }

        public bool Insert(Produit produit)
        {
            produit.Id = (_items.Count == 0) ? 1 : _items.Max(i => i.Id) + 1;
            _items.Add(produit);
            return true;
        }

        public bool Update(Produit produit)
        {
            Produit? p = _items.Where(i => i.Id == produit.Id).SingleOrDefault();
            if(p is null)
                return false;

            p.Prix = produit.Prix;
            return true;
        }
        
        public bool Delete(int id)
        {
            Produit? p = _items.Where(i => i.Id == id).SingleOrDefault();
            if (p is null)
                return false;

            _items.Remove(p);
            return true;
        }
    }
}
