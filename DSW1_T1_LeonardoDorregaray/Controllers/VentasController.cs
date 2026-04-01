using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using DSW1_T1_LeonardoDorregaray.Models;
using System.Data;

namespace DSW1_T1_LeonardoDorregaray.Controllers
{
    public class VentasController : Controller
    {
        private readonly IConfiguration configuration;

        public VentasController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        IEnumerable<VentasAnio> ListarVentasAnio(int year)
        {
            List<VentasAnio> ventas = new List<VentasAnio>();

            using (SqlConnection sqlConnection =
                   new SqlConnection(configuration["ConnectionStrings:database"]))
            {
                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand("usp_Ventas_Por_Anio", sqlConnection);
                sqlCommand.CommandType = CommandType.StoredProcedure;

        
                sqlCommand.Parameters.AddWithValue("@anio", year);

                SqlDataReader dr = sqlCommand.ExecuteReader();

                while (dr.Read())
                {
                    VentasAnio v = new VentasAnio()
                    {
                        num_venta = dr.GetInt32(0),
                        fec_venta = dr.GetDateTime(1),
                        nom_cliente = dr.GetString(2),
                        nom_venta = dr.GetString(3),
                        tot_venta = dr.GetDecimal(4)
                    };

                    ventas.Add(v);
                }

                dr.Close();
            }

            return ventas;
        }

        public IActionResult VentasPorAnio(int year = 0, int pagina = 1)
        {
            if (year == 0)
                year = DateTime.Now.Year;

            var lista = ListarVentasAnio(year);

            int filasPagina = 10;
            int totalFilas = lista.Count();

            var datosPagina = lista
                .Skip((pagina - 1) * filasPagina)
                .Take(filasPagina)
                .ToList();

            ViewBag.year = year;
            ViewBag.pagina = pagina;
            ViewBag.totalPaginas = (int)Math.Ceiling((double)totalFilas / filasPagina);
            ViewBag.hayDatos = totalFilas > 0;

            return View(datosPagina);
        }
    }
}
