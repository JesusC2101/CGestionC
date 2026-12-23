using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using GestionContrasenas.Models;

namespace GestionContrasenas.Services
{
    public class DataService
    {
        private readonly DatabaseService _db = DatabaseService.Instance;

        // ── Cargar todas (JOIN con Categorias para obtener el nombre) ──────
        public List<EntradaContrasena> Cargar()
        {
            var lista = new List<EntradaContrasena>();
            using var conn = _db.AbrirConexion();
            conn.Open();

            var cmd = conn.CreateCommand("""
                SELECT e.Id, e.Titulo, e.Descripcion, e.Usuario, e.Contrasena, e.Nota,
                       e.CategoriaId, IFNULL(c.Nombre,''), e.FechaCreacion, e.FechaModificacion
                FROM Entradas e
                LEFT JOIN Categorias c ON c.Id = e.CategoriaId
                ORDER BY e.Titulo COLLATE NOCASE
                """);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new EntradaContrasena
                {
                    Id                = Guid.Parse(reader.GetString(0)),
                    Titulo            = reader.GetString(1),
                    Descripcion       = reader.GetString(2),
                    Usuario           = reader.GetString(3),
                    Contrasena        = reader.GetString(4),
                    Nota              = reader.GetString(5),
                    CategoriaId       = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                    CategoriaNombre   = reader.GetString(7),
                    FechaCreacion     = DateTime.Parse(reader.GetString(8)),
                    FechaModificacion = DateTime.Parse(reader.GetString(9))
                });
            }
            return lista;
        }

        // ── Insertar ───────────────────────────────────────────────────────
        public void Insertar(EntradaContrasena entrada)
        {
            using var conn = _db.AbrirConexion();
            conn.Open();
            var cmd = conn.CreateCommand("""
                INSERT INTO Entradas
                    (Id, Titulo, Descripcion, Usuario, Contrasena, Nota,
                     CategoriaId, FechaCreacion, FechaModificacion)
                VALUES
                    ($id, $titulo, $desc, $usuario, $pass, $nota,
                     $catId, $creado, $modificado)
                """);
            BindParams(cmd, entrada);
            cmd.ExecuteNonQuery();
        }

        // ── Actualizar ─────────────────────────────────────────────────────
        public void Actualizar(EntradaContrasena entrada)
        {
            using var conn = _db.AbrirConexion();
            conn.Open();
            var cmd = conn.CreateCommand("""
                UPDATE Entradas SET
                    Titulo            = $titulo,
                    Descripcion       = $desc,
                    Usuario           = $usuario,
                    Contrasena        = $pass,
                    Nota              = $nota,
                    CategoriaId       = $catId,
                    FechaModificacion = $modificado
                WHERE Id = $id
                """);
            BindParams(cmd, entrada);
            cmd.ExecuteNonQuery();
        }

        // ── Eliminar ───────────────────────────────────────────────────────
        public void Eliminar(Guid id)
        {
            using var conn = _db.AbrirConexion();
            conn.Open();
            var cmd = conn.CreateCommand("DELETE FROM Entradas WHERE Id = $id");
            cmd.Parameters.AddWithValue("$id", id.ToString());
            cmd.ExecuteNonQuery();
        }

        // ── Parámetros ─────────────────────────────────────────────────────
        private static void BindParams(SqliteCommand cmd, EntradaContrasena e)
        {
            cmd.Parameters.AddWithValue("$id",         e.Id.ToString());
            cmd.Parameters.AddWithValue("$titulo",     e.Titulo);
            cmd.Parameters.AddWithValue("$desc",       e.Descripcion);
            cmd.Parameters.AddWithValue("$usuario",    e.Usuario);
            cmd.Parameters.AddWithValue("$pass",       e.Contrasena);
            cmd.Parameters.AddWithValue("$nota",       e.Nota);
            cmd.Parameters.AddWithValue("$catId",      e.CategoriaId.HasValue ? e.CategoriaId.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("$creado",     e.FechaCreacion.ToString("O"));
            cmd.Parameters.AddWithValue("$modificado", e.FechaModificacion.ToString("O"));
        }
    }
}
