using Lab05_QuitoSantiago;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;


namespace Lab05_QuitoSantiago
{


    public class Conexion
    {
        // Cadena de conexión definida a nivel de clase
        private const string _connectionString =
            @"Server=DESKTOP-48U9VVO\SQLEXPRESS;Database=NeptunoDBC;
              User Id=sidneyquito;Password=123456;TrustServerCertificate=True;";
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // Insertar cliente con ExecuteNonQuery
        public void RegistrarCliente(Cliente cliente)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("dbo.USP_InsertCliente", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.NVarChar, 10) { Value = cliente.IdCliente });
            cmd.Parameters.Add(new SqlParameter("@NombreCompañia", SqlDbType.NVarChar, 100) { Value = cliente.NombreCompañia });
            cmd.Parameters.Add(new SqlParameter("@NombreContacto", SqlDbType.NVarChar, 100) { Value = cliente.NombreContacto });
            cmd.Parameters.Add(new SqlParameter("@CargoContacto", SqlDbType.NVarChar, 50) { Value = (object)cliente.CargoContacto ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.NVarChar, 200) { Value = (object)cliente.Direccion ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Ciudad", SqlDbType.NVarChar, 50) { Value = (object)cliente.Ciudad ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Region", SqlDbType.NVarChar, 50) { Value = (object)cliente.Region ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@CodPostal", SqlDbType.NVarChar, 20) { Value = (object)cliente.CodPostal ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Pais", SqlDbType.NVarChar, 50) { Value = (object)cliente.Pais ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NVarChar, 20) { Value = (object)cliente.Telefono ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Fax", SqlDbType.NVarChar, 20) { Value = (object)cliente.Fax ?? DBNull.Value });

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void ActualizarCliente(Cliente cliente)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("USP_UpdateCliente", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.NVarChar, 10) { Value = cliente.IdCliente });
            cmd.Parameters.Add(new SqlParameter("@NombreCompañia", SqlDbType.NVarChar, 100) { Value = cliente.NombreCompañia });
            cmd.Parameters.Add(new SqlParameter("@NombreContacto", SqlDbType.NVarChar, 100) { Value = cliente.NombreContacto });
            cmd.Parameters.Add(new SqlParameter("@CargoContacto", SqlDbType.NVarChar, 50) { Value = (object)cliente.CargoContacto ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Direccion", SqlDbType.NVarChar, 200) { Value = (object)cliente.Direccion ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Ciudad", SqlDbType.NVarChar, 50) { Value = (object)cliente.Ciudad ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Region", SqlDbType.NVarChar, 50) { Value = (object)cliente.Region ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@CodPostal", SqlDbType.NVarChar, 20) { Value = (object)cliente.CodPostal ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Pais", SqlDbType.NVarChar, 50) { Value = (object)cliente.Pais ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Telefono", SqlDbType.NVarChar, 20) { Value = (object)cliente.Telefono ?? DBNull.Value });
            cmd.Parameters.Add(new SqlParameter("@Fax", SqlDbType.NVarChar, 20) { Value = (object)cliente.Fax ?? DBNull.Value });

            con.Open();
            cmd.ExecuteNonQuery();
        }

        // Listar clientes con DataReader
        public List<Cliente> ListarClientes()
        {
            var clientes = new List<Cliente>();

            using var sqlConnection = new SqlConnection(_connectionString);
            sqlConnection.Open();

            using var sqlCommand = new SqlCommand("dbo.USP_LogicListarClientes", sqlConnection);
            sqlCommand.CommandType = CommandType.StoredProcedure;

            using SqlDataReader reader = sqlCommand.ExecuteReader();
            while (reader.Read())
            {
                var cliente = new Cliente
                {
                    IdCliente = reader["idCliente"].ToString(),
                    NombreCompañia = reader["NombreCompañia"].ToString(),
                    NombreContacto = reader["NombreContacto"].ToString(),
                    CargoContacto = reader["CargoContacto"].ToString(),
                    Direccion = reader["Direccion"].ToString(),
                    Ciudad = reader["Ciudad"].ToString(),
                    Region = reader["Region"].ToString(),
                    CodPostal = reader["CodPostal"].ToString(),
                    Pais = reader["Pais"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    Fax = reader["Fax"].ToString(),
                    Activo = Convert.ToBoolean(reader["Activo"])
                };

                clientes.Add(cliente);
            }

            return clientes;
        }

        // Eliminar cliente con ExecuteNonQuery
        public void EliminarCliente(string idCliente)
        {
            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("USP_LogicDeleteCliente", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(new SqlParameter("@idCliente", SqlDbType.NVarChar, 10) { Value = idCliente });

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<Cliente> BuscarClientes(string nombre)
        {
            var clientes = new List<Cliente>();

            using var con = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("USP_BuscarClientes", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new SqlParameter("@Texto", SqlDbType.NVarChar, 100) { Value = nombre });

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                clientes.Add(new Cliente
                {
                    IdCliente = reader["idCliente"].ToString(),
                    NombreCompañia = reader["NombreCompañia"].ToString(),
                    NombreContacto = reader["NombreContacto"].ToString(),
                    CargoContacto = reader["CargoContacto"].ToString(),
                    Direccion = reader["Direccion"].ToString(),
                    Ciudad = reader["Ciudad"].ToString(),
                    Region = reader["Region"].ToString(),
                    CodPostal = reader["CodPostal"].ToString(),
                    Pais = reader["Pais"].ToString(),
                    Telefono = reader["Telefono"].ToString(),
                    Fax = reader["Fax"].ToString(),
                    Activo = Convert.ToBoolean(reader["Activo"])
                });
            }

            return clientes;
        }

    }
}
