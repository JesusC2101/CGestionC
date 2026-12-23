using System;
using GestionContrasenas.Models;

namespace GestionContrasenas.ViewModels
{
    public class EntradaViewModel : BaseViewModel
    {
        private readonly EntradaContrasena _modelo;

        public EntradaViewModel(EntradaContrasena modelo)
        {
            _modelo = modelo;
        }

        public Guid Id => _modelo.Id;

        public string Titulo
        {
            get => _modelo.Titulo;
            set { _modelo.Titulo = value; OnPropertyChanged(); }
        }

        public string Descripcion
        {
            get => _modelo.Descripcion;
            set { _modelo.Descripcion = value; OnPropertyChanged(); }
        }

        public string Usuario
        {
            get => _modelo.Usuario;
            set { _modelo.Usuario = value; OnPropertyChanged(); }
        }

        public string Contrasena
        {
            get => _modelo.Contrasena;
            set { _modelo.Contrasena = value; OnPropertyChanged(); }
        }

        public string Nota
        {
            get => _modelo.Nota;
            set { _modelo.Nota = value; OnPropertyChanged(); }
        }

        public int? CategoriaId
        {
            get => _modelo.CategoriaId;
            set { _modelo.CategoriaId = value; OnPropertyChanged(); }
        }

        public string CategoriaNombre
        {
            get => _modelo.CategoriaNombre;
            set { _modelo.CategoriaNombre = value; OnPropertyChanged(); }
        }

        public DateTime FechaCreacion => _modelo.FechaCreacion;

        public DateTime FechaModificacion
        {
            get => _modelo.FechaModificacion;
            set { _modelo.FechaModificacion = value; OnPropertyChanged(); }
        }

        // Visibilidad contraseña en la lista
        private bool _contrasenaVisible;
        public bool ContrasenaVisible
        {
            get => _contrasenaVisible;
            set
            {
                Set(ref _contrasenaVisible, value);
                OnPropertyChanged(nameof(ContrasenaDisplay));
            }
        }

        public string ContrasenaDisplay =>
            _contrasenaVisible
                ? _modelo.Contrasena
                : new string('•', Math.Min(_modelo.Contrasena.Length, 12));

        public EntradaContrasena ObtenerModelo() => _modelo;
    }
}
