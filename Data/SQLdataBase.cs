using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace Aula_07._07._2026.Data
{
    public class SQLdataBase
    {
        private readonly string connectionString =
            "Server=UO624LBM4092905\\SQLEXPRESS;" +
            "Database=Miguel_06_07_2026;" +
            "Trusted_Connection=True;" +
            "TrustServerCertificate=True;";

        public void ListarClientes()
        {
            using SqlConnection conexao = new SqlConnection(connectionString);

            try
            {
                conexao.Open();

                string sql = "SELECT * FROM Clientes";

                using SqlCommand comando = new SqlCommand(sql, conexao);
                using SqlDataReader leitor = comando.ExecuteReader();

                while (leitor.Read())
                {
                    Console.WriteLine(
                        $"{leitor["Id"]} - {leitor["Nome"]} - {leitor["Idade"]}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
        public SQLdataBase()
        {
            Console.WriteLine("Repositório linkado com sucesso");
        }
        public void ListarClienteEspecifico(string objeto)
        {
            using SqlConnection conexao = new SqlConnection(connectionString);

            try
            {
                conexao.Open();

                string sql = $"SELECT {objeto} FROM Clientes";

                using SqlCommand comando = new SqlCommand(sql, conexao);
                using SqlDataReader leitor = comando.ExecuteReader();

                while (leitor.Read())
                {
                    Console.WriteLine(
                        $"{leitor["Id"]} - {leitor["Nome"]} - {leitor["Idade"]}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }
}