using System.ComponentModel.DataAnnotations;

namespace DSW1_T1_LeonardoDorregaray.Models
{
    public class Categoria
    {
        [Display(Name = "Codigo")]
        public int cod_cat { get; set; }

        [Display(Name = "Categoria")]
        public string nom_cat { get; set; }
    }
}