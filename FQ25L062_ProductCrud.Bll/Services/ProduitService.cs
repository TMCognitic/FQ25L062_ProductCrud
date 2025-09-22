using FQ25L062_ProductCrud.Bll.Entities;
using FQ25L062_ProductCrud.Bll.Mappers;
using FQ25L062_ProductCrud.Bll.Repositories;
using DE = FQ25L062_ProductCrud.Dal.Entities;
using DR = FQ25L062_ProductCrud.Dal.Repositories;

namespace FQ25L062_ProductCrud.Bll.Services
{
    public class ProduitService : IProduitRepository
    {
        private readonly DR.IProduitRepository _dalRepository;

        public ProduitService(DR.IProduitRepository dalRepository)
        {
            _dalRepository = dalRepository;
        }     

        public IEnumerable<Produit> Get()
        {
            return _dalRepository.Get().Select(p => p.ToBll());
        }

        public Produit? Get(int id)
        {
            return _dalRepository.Get(id)?.ToBll();
        }

        public bool Insert(Produit produit)
        {
            return _dalRepository.Insert(produit.ToDal());
        }

        public bool Update(int id, Produit produit)
        {
            DE.Produit p = produit.ToDal();
            p.Id = id;
            return _dalRepository.Update(p);
        }

        public bool Delete(int id)
        {
            return _dalRepository.Delete(id);
        }
    }
}
