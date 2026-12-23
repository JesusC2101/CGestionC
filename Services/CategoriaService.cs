using System.Collections.Generic;
using GestionContrasenas.Models;

namespace GestionContrasenas.Services
{
    public class CategoriaService
    {
        private readonly DatabaseService _db = DatabaseService.Instance;

        // ── Cargar todas ───────────────────────────────────────────────────
        public List<Categoria> Cargar()
        {
            var lista = new List<Categoria>();
            using var conn = _db.AbrirConexion();
            conn.Open();
            var cmd = conn.CreateCommand("SELECT Id, Nombre FROM Categorias ORDER BY Nombre COLLATE NOCASE");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                lista.Add(new Categoria { Id = reader.GetInt32(0), Nombre = reader.GetString(1) });
            return lista;
        }

        // ── Añadir nueva ───────────────────────────────────────────────────
        public Categoria Añadir(string nombre)
        {
            using var conn = _db.AbrirConexion();
            conn.Open();

            var insert = conn.CreateCommand("INSERT OR IGNORE INTO Categorias (Nombre) VALUES ($nombre)");
            insert.Parameters.AddWithValue("$nombre", nombre.Trim());
            insert.ExecuteNonQuery();

            var select = conn.CreateCommand("SELECT Id, Nombre FROM Categorias WHERE Nombre = $nombre COLLATE NOCASE");
            select.Parameters.AddWithValue("$nombre", nombre.Trim());
            using var reader = select.ExecuteReader();
            reader.Read();
            return new Categoria { Id = reader.GetInt32(0), Nombre = reader.GetString(1) };
        }

        // ── Eliminar ───────────────────────────────────────────────────────
        public void Eliminar(int id)
        {
            using var conn = _db.AbrirConexion();
            conn.Open();
            var cmd = conn.CreateCommand("DELETE FROM Categorias WHERE Id = $id");
            cmd.Parameters.AddWithValue("$id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
