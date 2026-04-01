using DSW1_T1_LeonardoDorregaray.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using static System.Net.WebRequestMethods;

namespace DSW1_T1_LeonardoDorregaray.Controllers
{
    public class ExamenT1Controller : Controller
    {
        private readonly IConfiguration configuration;

        public ExamenT1Controller(IConfiguration configuration)
        {
            this.configuration = configuration;
        }


        IEnumerable<Categoria> TotalidadCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();

            using (SqlConnection sqlConnection =
                   new SqlConnection(configuration["ConnectionStrings:cn"]))
            {
                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand("usp_Listar_Categorias", sqlConnection);
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                SqlDataReader dr = sqlCommand.ExecuteReader();

                while (dr.Read())
                {
                    Categoria c = new Categoria()
                    {
                        cod_cat = dr.GetInt32(0),
                        nom_cat = dr.GetString(1)
                    };

                    categorias.Add(c);
                }

                dr.Close();
            }

            return categorias;
        }


        IEnumerable<Articulo> TotalidadArticulos()
        {
            List<Articulo> articulos = new List<Articulo>();

            using (SqlConnection sqlConnection =
                   new SqlConnection(configuration["ConnectionStrings:cn"]))
            {
                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand("usp_Listar_Articulos", sqlConnection);
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                SqlDataReader dr = sqlCommand.ExecuteReader();

                while (dr.Read())
                {
                    Articulo a = new Articulo()
                    {
                        cod_art = dr.GetString(0),
                        nom_art = dr.GetString(1),
                        uni_med = dr.GetString(2),
                        pre_art = dr.GetDecimal(3),
                        stk_art = dr.GetInt32(4),
                        nom_cat = dr.GetString(5)
                    };

                    articulos.Add(a);
                }

                dr.Close();
            }

            return articulos;
        }


        string guardarArticulo(Articulo articulo)
        {
            string mensaje = "";

            using (SqlConnection sqlConnection =
                   new SqlConnection(configuration["ConnectionStrings:cn"]))
            {
                sqlConnection.Open();

                SqlCommand sqlCommand = new SqlCommand("usp_Insertar_Articulo", sqlConnection);
                sqlCommand.CommandType = System.Data.CommandType.StoredProcedure;

                sqlCommand.Parameters.AddWithValue("@cod_art", articulo.cod_art);
                sqlCommand.Parameters.AddWithValue("@nom_art", articulo.nom_art);
                sqlCommand.Parameters.AddWithValue("@uni_med", articulo.uni_med);
                sqlCommand.Parameters.AddWithValue("@pre_art", articulo.pre_art);
                sqlCommand.Parameters.AddWithValue("@stk_art", articulo.stk_art);
                sqlCommand.Parameters.AddWithValue("@cod_cat", articulo.cod_cat);

                sqlCommand.ExecuteNonQuery();

                mensaje = "Artículo registrado correctamente";
            }

            return mensaje;
        }



        public IActionResult Listar()
        {
  
            return View(TotalidadArticulos());
        }


        public IActionResult Agregar()
        {
            ViewBag.Categorias = TotalidadCategorias();
            return View(new Articulo());
        }

        [HttpPost]
        public IActionResult Agregar(Articulo articulo)
        {
            ViewBag.Mensaje = guardarArticulo(articulo);
            ViewBag.Categorias = TotalidadCategorias();      
            return View(new Articulo());
        }

    }
}

// https://localhost:XXXX/ExamenT1/Listar