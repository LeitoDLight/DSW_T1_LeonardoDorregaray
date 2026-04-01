using System.ComponentModel.DataAnnotations;

namespace DSW1_T1_LeonardoDorregaray.Models
{
    public class VentasAnio
    {
        [Display(Name = "Nro Venta")]
        public int num_venta { get; set; }

        [Display(Name = "Fecha")]
        public DateTime fec_venta { get; set; }

        [Display(Name = "Cliente")]
        public string nom_cliente { get; set; }

        [Display(Name = "Vendedor")]
        public string nom_venta { get; set; }

        [Display(Name = "Total")]
        public decimal tot_venta { get; set; }
    }
}