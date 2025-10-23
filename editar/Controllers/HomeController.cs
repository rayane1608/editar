using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using POO_MVC.Models;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Asn1;

namespace POO_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Cadastrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastrar(string usuario, string senha)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
            {
                ViewData["Message"] = "O nome do usuário e a senha não podem estar vazios. ";
                return View();
            }

            string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456;";
            string query = "INSERT INTO login (usuario, senha) VALUES (@usuario, @senha);";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@usuario", usuario);
                command.Parameters.AddWithValue("@senha", senha);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "Usuário foi cadastrado com sucesso!"
                    : "Ocorreu um erro e o usuário não foi cadastrado.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }
        public IActionResult Editar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Editar(int id, string usuario, string senha)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
            {
                ViewData["Message"] = "O nome do usuário e a senha não podem estar vazios. ";
                return View();
            }

            string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456;";
            string query = "UPDATE login SET usuario = @usuario, senha = @senha WHERE id = @id;";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@usuario", usuario);
                command.Parameters.AddWithValue("@senha", senha);
                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "O usuário foi alterado com sucesso!"
                    : "Ocorreu um erro e o usuário não foi cadastrado.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }
        public IActionResult Excluir()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Excluir(int id, string usuario, string senha)
        {
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
            {
                ViewData["Message"] = "O nome do usuário e a senha não podem estar vazios. ";
                return View();
            }

            string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456;";
            string query = "DELETE FROM login WHERE id = @id AND usuario = @usuario AND senha =  @senha ;";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@usuario", usuario);
                command.Parameters.AddWithValue("@senha", senha);
                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                int linhasAfetadas = command.ExecuteNonQuery();

                ViewData["Message"] = linhasAfetadas > 0
                    ? "O usuário excluido com sucesso!"
                    : "Ocorreu um erro e o usuário não foi cadastrado.";
            }

            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }

        public IActionResult listar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult listar(int id)
        {
            string connectionString = "Server=localhost;Database=cad_login;Uid=root;Pwd=123456;";
            string query = "SELECT * FROM login WHERE id = @id;";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@id", id);
                connection.Open();

                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ViewData["Message"] = "Usuário encontrado!";
                    ViewData["UsuarioEncontrado"] = reader["Usuario"].ToString();
                    ViewData["SenhaEncontrado"] = reader["Senha"].ToString();
                }
                else
                {
                    ViewData["Message"] = "Usuário não encontrado";
                }
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";

            }
            return View();
        }
    }
}
