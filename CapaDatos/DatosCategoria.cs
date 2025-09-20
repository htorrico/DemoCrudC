using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DatosCategoria
    {
        private const string _connectionString =
         @"Server=HUGO\SQLEXPRESS01;Database=Neptuno;Trusted_Connection=True;TrustServerCertificate=True;";

        public void Create(string name)
        {
            int cantidad = Read().Count;

            Categoria categoria = new Categoria
            {
                IdCategoria = cantidad + 1,
                NombreCategoria = name,
                Activo = true
            };

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.Categorias_Insertar", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add(new SqlParameter("@idcategoria", SqlDbType.Int) { Value = categoria.IdCategoria });
            cmd.Parameters.Add(new SqlParameter("@nombrecategoria", SqlDbType.VarChar, 100) { Value = categoria.NombreCategoria });

            // El tipo TEXT es legado pero lo respetamos porque está en la tabla.
            var pDescripcion = new SqlParameter("@descripcion", SqlDbType.Text);
            pDescripcion.Value = (object?)categoria.Descripcion ?? DBNull.Value;
            cmd.Parameters.Add(pDescripcion);

            var pActivo = new SqlParameter("@Activo", SqlDbType.Bit);
            pActivo.Value = (object?)categoria.Activo ?? DBNull.Value;
            cmd.Parameters.Add(pActivo);

            var pCod = new SqlParameter("@CodCategoria", SqlDbType.VarChar, 50);
            pCod.Value = (object?)categoria.CodCategoria ?? DBNull.Value;
            cmd.Parameters.Add(pCod);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public List<Categoria> Read()
        {
            var resultado = new List<Categoria>();

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.Categorias_Listar", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            con.Open();
            using var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            while (reader.Read())
            {
                int iId = reader.GetOrdinal("idcategoria");
                int iNombre = reader.GetOrdinal("nombrecategoria");
                int iDescripcion = reader.GetOrdinal("descripcion");
                int iActivo = reader.GetOrdinal("Activo");
                int iCodCategoria = reader.GetOrdinal("CodCategoria");

                var categoria = new Categoria
                {
                    IdCategoria = reader.GetInt32(iId),
                    NombreCategoria = reader.GetString(iNombre),
                    Descripcion = reader.IsDBNull(iDescripcion) ? null : reader.GetString(iDescripcion),
                    Activo = reader.IsDBNull(iActivo) ? (bool?)null : reader.GetBoolean(iActivo),
                    CodCategoria = reader.IsDBNull(iCodCategoria) ? null : reader.GetString(iCodCategoria),
                };
                resultado.Add(categoria);
            }
            con.Close();

            return resultado;
        }


    }

}
