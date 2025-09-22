using System.ComponentModel.DataAnnotations;

namespace FQ25L062_ProductCrud.Models.Forms
{
    public class CreerProduitForm
    {
        [Required]
        [StringLength(50, MinimumLength = 1)]
        public string Nom { get; set; }
        [Range(0.01, double.MaxValue)]
        public double Prix { get; set; }
    }
}
