using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace GestionContrasenas.Services
{
    /// <summary>
    /// Gestión de credenciales de acceso a la app almacenadas en SQLite.
    /// La contraseña se guarda como SHA-256(pass + salt), nunca en texto plano.
    /// </summary>
    public class AuthService
    {
        private readonly DatabaseService _db = DatabaseService.Instance;

        // ── ¿Existen credenciales ya configuradas? ─────────────────────────
        public bool ExisteCredencial()
        {
            using var conn = _db.AbrirConexion();
            conn.Open();
            var cmd = conn.CreateCommand("SELECT COUNT(*) FROM Credenciales");
            return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
        }

        // ── Registrar usuario por primera vez ──────────────────────────────
        public void Registrar(string usuario, string contrasena)
        {
            string salt = GenerarSalt();
            string hash = Hashear(contrasena, salt);

            using var conn = _db.AbrirConexion();
            conn.Open();

            var cmd = conn.CreateCommand("""
                INSERT INTO Credenciales (Id, Usuario, Hash, Salt)
                VALUES (1, $usuario, $hash, $salt)
                """);
            cmd.Parameters.AddWithValue("$usuario", usuario.Trim());
            cmd.Parameters.AddWithValue("$hash",    hash);
            cmd.Parameters.AddWithValue("$salt",    salt);
            cmd.ExecuteNonQuery();
        }

        // ── Validar login ──────────────────────────────────────────────────
        public bool Validar(string usuario, string contrasena)
        {
            using var conn = _db.AbrirConexion();
            conn.Open();

            var cmd = conn.CreateCommand("SELECT Usuario, Hash, Salt FROM Credenciales WHERE Id = 1");
            using var reader = cmd.ExecuteReader();

            if (!reader.Read()) return false;

            string dbUsuario = reader.GetString(0);
            string dbHash    = reader.GetString(1);
            string dbSalt    = reader.GetString(2);

            bool usuarioOk = string.Equals(dbUsuario, usuario.Trim(), StringComparison.OrdinalIgnoreCase);
            bool passOk    = Hashear(contrasena, dbSalt) == dbHash;
            return usuarioOk && passOk;
        }

        // ── Helpers ────────────────────────────────────────────────────────
        private static string GenerarSalt()
            => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        private static string Hashear(string contrasena, string salt)
        {
            byte[] data = Encoding.UTF8.GetBytes(contrasena + salt);
            byte[] hash = SHA256.HashData(data);
            return Convert.ToBase64String(hash);
        }
    }
}
