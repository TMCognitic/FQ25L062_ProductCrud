using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace FQ25L062_ProductCrud.Models.Forms
{
    public class ChangerPrixForm
    {
        [ReadOnly(true)]
        public string Nom { get; set; }
        [Range(0.01, double.MaxValue)]
        public double Prix { get; set; }
    }
}
