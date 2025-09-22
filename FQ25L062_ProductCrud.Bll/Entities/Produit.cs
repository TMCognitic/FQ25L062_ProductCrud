namespace FQ25L062_ProductCrud.Bll.Entities
{
#nullable disable
    public class Produit
    {
        public int Id { get; }
        public string Nom { get; }
        public double Prix { get; set; }

        public Produit(string nom, double prix)
        {
            Nom = nom;
            Prix = prix;
        }

        internal Produit(int id, string nom, double prix) : this(nom, prix)
        {
            Id = id;
        }
    }
}
