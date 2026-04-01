using System.ComponentModel.DataAnnotations;

namespace DSW1_T1_LeonardoDorregaray.Models
{
    public class Articulo
    {
        [Display(Name = "Codigo")]
        public string cod_art { get; set; }

        [Display(Name = "Articulo")]
        public string nom_art { get; set; }

        [Display(Name = "Unidad")]
        public string uni_med { get; set; }

        [Display(Name = "Precio")]
        public decimal pre_art { get; set; }

        [Display(Name = "Stock")]
        public int stk_art { get; set; }

        [Display(Name = "Categoria")]
        public int cod_cat { get; set; }

        [Display(Name = "Nombre Categoria")]
        public string nom_cat { get; set; }
    }
}