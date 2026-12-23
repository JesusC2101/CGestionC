using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace GestionContrasenas.Services
{
    public class DatabaseService
    {
        private static DatabaseService? _instance;
        public static DatabaseService Instance => _instance ??= new DatabaseService();

        public string DbPath { get; }

        private DatabaseService()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PassVault");
            Directory.CreateDirectory(folder);
            DbPath = Path.Combine(folder, "passvault.db");

            InicializarEsquema();
        }

        public SqliteConnection AbrirConexion()
            => new SqliteConnection($"Data Source={DbPath}");

        private void InicializarEsquema()
        {
            using var conn = AbrirConexion();
            conn.Open();

            // ── Categorías ─────────────────────────────────────────────────
            conn.CreateCommand("""
                CREATE TABLE IF NOT EXISTS Categorias (
                    Id     INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre TEXT NOT NULL UNIQUE COLLATE NOCASE
                )
                """).ExecuteNonQuery();

            // Insertar categorías por defecto si la tabla está vacía
            conn.CreateCommand("""
                INSERT OR IGNORE INTO Categorias (Nombre) VALUES
                    ('Correo'),
                    ('Banco'),
                    ('Aeronáutica'),
                    ('Música'),
                    ('Redes sociales'),
                    ('Trabajo'),
                    ('Otros')
                """).ExecuteNonQuery();

            // ── Entradas ───────────────────────────────────────────────────
            conn.CreateCommand("""
                CREATE TABLE IF NOT EXISTS Entradas (
                    Id                TEXT PRIMARY KEY,
                    Titulo            TEXT NOT NULL,
                    Descripcion       TEXT NOT NULL DEFAULT '',
                    Usuario           TEXT NOT NULL,
                    Contrasena        TEXT NOT NULL,
                    Nota              TEXT NOT NULL DEFAULT '',
                    CategoriaId       INTEGER REFERENCES Categorias(Id) ON DELETE SET NULL,
                    FechaCreacion     TEXT NOT NULL,
                    FechaModificacion TEXT NOT NULL
                )
                """).ExecuteNonQuery();

            // Migración: añadir CategoriaId si la BD ya existía sin ella
            try
            {
                conn.CreateCommand(
                    "ALTER TABLE Entradas ADD COLUMN CategoriaId INTEGER REFERENCES Categorias(Id) ON DELETE SET NULL"
                ).ExecuteNonQuery();
            }
            catch { /* columna ya existe, ignorar */ }

            // ── Credenciales ───────────────────────────────────────────────
            conn.CreateCommand("""
                CREATE TABLE IF NOT EXISTS Credenciales (
                    Id      INTEGER PRIMARY KEY CHECK (Id = 1),
                    Usuario TEXT NOT NULL,
                    Hash    TEXT NOT NULL,
                    Salt    TEXT NOT NULL
                )
                """).ExecuteNonQuery();
        }
    }

    internal static class SqliteConnectionExtensions
    {
        internal static SqliteCommand CreateCommand(this SqliteConnection conn, string sql)
        {
            var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            return cmd;
        }
    }
}
