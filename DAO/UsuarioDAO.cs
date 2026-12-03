using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class UsuarioDAO
    {
        public Usuario? Autenticar(string login, string senha)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "SELECT id_usuario, nome, login, perfil, ativo FROM Usuarios WHERE login = @login AND senha = @senha AND ativo = TRUE";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@login", login);
            cmd.Parameters.AddWithValue("@senha", senha);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Usuario
                {
                    IdUsuario = reader.GetInt32("id_usuario"),
                    Nome = reader.GetString("nome"),
                    Login = reader.GetString("login"),
                    Perfil = reader.GetString("perfil"),
                    Ativo = reader.GetBoolean("ativo")
                };
            }
            return null;
        }

        public List<Usuario> ListarTodos()
        {
            var lista = new List<Usuario>();
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "SELECT id_usuario, nome, login, perfil, ativo FROM Usuarios ORDER BY nome";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Usuario
                {
                    IdUsuario = reader.GetInt32("id_usuario"),
                    Nome = reader.GetString("nome"),
                    Login = reader.GetString("login"),
                    Perfil = reader.GetString("perfil"),
                    Ativo = reader.GetBoolean("ativo")
                });
            }
            return lista;
        }

        public void Inserir(Usuario u)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "INSERT INTO Usuarios (nome, login, senha, perfil, ativo) VALUES (@nome, @login, @senha, @perfil, @ativo)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@login", u.Login);
            cmd.Parameters.AddWithValue("@senha", u.Senha);
            cmd.Parameters.AddWithValue("@perfil", u.Perfil);
            cmd.Parameters.AddWithValue("@ativo", u.Ativo);
            cmd.ExecuteNonQuery();
        }

        public void Atualizar(Usuario u)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = string.IsNullOrWhiteSpace(u.Senha)
                ? "UPDATE Usuarios SET nome = @nome, login = @login, perfil = @perfil, ativo = @ativo WHERE id_usuario = @id"
                : "UPDATE Usuarios SET nome = @nome, login = @login, senha = @senha, perfil = @perfil, ativo = @ativo WHERE id_usuario = @id";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", u.Nome);
            cmd.Parameters.AddWithValue("@login", u.Login);
            if (!string.IsNullOrWhiteSpace(u.Senha))
                cmd.Parameters.AddWithValue("@senha", u.Senha);
            cmd.Parameters.AddWithValue("@perfil", u.Perfil);
            cmd.Parameters.AddWithValue("@ativo", u.Ativo);
            cmd.Parameters.AddWithValue("@id", u.IdUsuario);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idUsuario)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "DELETE FROM Usuarios WHERE id_usuario = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idUsuario);
            cmd.ExecuteNonQuery();
        }
    }
}