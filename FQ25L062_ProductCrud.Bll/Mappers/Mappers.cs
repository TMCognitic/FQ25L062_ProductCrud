using FQ25L062_ProductCrud.Bll.Entities;
using DE = FQ25L062_ProductCrud.Dal.Entities;

namespace FQ25L062_ProductCrud.Bll.Mappers
{
    internal static class Mappers
    {
        internal static DE.Produit ToDal(this Produit produit)
        {
            return new DE.Produit() { Id = produit.Id, Nom = produit.Nom, Prix = produit.Prix };
        }

        internal static Produit ToBll(this DE.Produit produit)
        {
            return new Produit(produit.Id, produit.Nom, produit.Prix);
        }
    }
}
