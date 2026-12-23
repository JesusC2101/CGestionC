using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using GestionContrasenas.Models;
using GestionContrasenas.Services;

namespace GestionContrasenas.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly DataService _dataService = new();
        private List<EntradaViewModel> _todasLasEntradas = new();

        // ── Colección enlazada a la lista ──────────────────────────────────
        public ObservableCollection<EntradaViewModel> Entradas { get; } = new();

        // ── Búsqueda ───────────────────────────────────────────────────────
        private string _textoBusqueda = string.Empty;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                Set(ref _textoBusqueda, value);
                FiltrarEntradas();
                OnPropertyChanged(nameof(HayBusqueda));
            }
        }

        public bool HayBusqueda => !string.IsNullOrEmpty(_textoBusqueda);

        private int _totalFiltradas;
        public int TotalFiltradas
        {
            get => _totalFiltradas;
            set => Set(ref _totalFiltradas, value);
        }

        public bool MostrarVacio => Entradas.Count == 0;

        // ── Comandos ───────────────────────────────────────────────────────
        public RelayCommand NuevaEntradaCmd    { get; }
        public RelayCommand EditarEntradaCmd   { get; }
        public RelayCommand EliminarEntradaCmd { get; }
        public RelayCommand LimpiarBusquedaCmd { get; }
        public RelayCommand CopiarUsuarioCmd   { get; }
        public RelayCommand CopiarContrasenaCmd{ get; }
        public RelayCommand ToggleContrasenaCmd{ get; }

        // ── Eventos ────────────────────────────────────────────────────────
        public event Action<EntradaViewModel?>? SolicitarDialogo;
        public event Action<string>?            MostrarNotificacion;

        public MainViewModel()
        {
            NuevaEntradaCmd    = new RelayCommand(_ => AbrirDialogo(null));
            EditarEntradaCmd   = new RelayCommand(p => AbrirDialogo(p as EntradaViewModel), p => p is EntradaViewModel);
            EliminarEntradaCmd = new RelayCommand(p => Eliminar(p as EntradaViewModel),     p => p is EntradaViewModel);
            LimpiarBusquedaCmd = new RelayCommand(_ => TextoBusqueda = string.Empty);
            CopiarUsuarioCmd   = new RelayCommand(p => Copiar((p as EntradaViewModel)?.Usuario,    "Usuario copiado"));
            CopiarContrasenaCmd= new RelayCommand(p => Copiar((p as EntradaViewModel)?.Contrasena, "Contraseña copiada"));
            ToggleContrasenaCmd= new RelayCommand(p => ToggleContrasena(p as EntradaViewModel));

            CargarDatos();
        }

        // ── Carga inicial ──────────────────────────────────────────────────
        private void CargarDatos()
        {
            var modelos = _dataService.Cargar();
            _todasLasEntradas = modelos.Select(m => new EntradaViewModel(m)).ToList();
            FiltrarEntradas();
        }

        // ── Filtrado en tiempo real ────────────────────────────────────────
        private void FiltrarEntradas()
        {
            var filtro = _textoBusqueda.Trim().ToLowerInvariant();

            var resultado = string.IsNullOrEmpty(filtro)
                ? _todasLasEntradas
                : _todasLasEntradas.Where(e =>
                    e.Titulo.ToLowerInvariant().Contains(filtro)      ||
                    e.Usuario.ToLowerInvariant().Contains(filtro)     ||
                    e.Descripcion.ToLowerInvariant().Contains(filtro) ||
                    e.Nota.ToLowerInvariant().Contains(filtro));

            Entradas.Clear();
            foreach (var e in resultado.OrderBy(e => e.Titulo, StringComparer.OrdinalIgnoreCase))
                Entradas.Add(e);

            TotalFiltradas = Entradas.Count;
            OnPropertyChanged(nameof(MostrarVacio));
        }

        // ── Dialogo nueva / edición ────────────────────────────────────────
        private void AbrirDialogo(EntradaViewModel? entrada) =>
            SolicitarDialogo?.Invoke(entrada);

        public void GuardarEntrada(EntradaViewModel entrada, bool esNueva)
        {
            entrada.FechaModificacion = DateTime.Now;
            var modelo = entrada.ObtenerModelo();

            if (esNueva)
            {
                _dataService.Insertar(modelo);
                _todasLasEntradas.Add(entrada);
            }
            else
            {
                _dataService.Actualizar(modelo);
                // Sustituir el vm existente con los datos actualizados
                var idx = _todasLasEntradas.FindIndex(e => e.Id == entrada.Id);
                if (idx >= 0) _todasLasEntradas[idx] = entrada;
            }

            FiltrarEntradas();
        }

        // ── Eliminar ───────────────────────────────────────────────────────
        private void Eliminar(EntradaViewModel? entrada)
        {
            if (entrada is null) return;

            var r = MessageBox.Show(
                $"¿Eliminar la entrada «{entrada.Titulo}»?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (r != MessageBoxResult.Yes) return;

            _dataService.Eliminar(entrada.Id);
            _todasLasEntradas.RemoveAll(e => e.Id == entrada.Id);
            FiltrarEntradas();
            MostrarNotificacion?.Invoke("Entrada eliminada");
        }

        // ── Copiar al portapapeles ─────────────────────────────────────────
        private void Copiar(string? texto, string mensaje)
        {
            if (string.IsNullOrEmpty(texto)) return;
            Clipboard.SetText(texto);
            MostrarNotificacion?.Invoke(mensaje);
        }

        // ── Toggle visibilidad contraseña ──────────────────────────────────
        private static void ToggleContrasena(EntradaViewModel? entrada)
        {
            if (entrada is null) return;
            entrada.ContrasenaVisible = !entrada.ContrasenaVisible;
        }
    }
}
