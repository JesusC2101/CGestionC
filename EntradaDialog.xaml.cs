using System.Linq;
using System.Windows;
using System.Windows.Controls;
using GestionContrasenas.Helpers;
using GestionContrasenas.Models;
using GestionContrasenas.Services;
using GestionContrasenas.ViewModels;

namespace GestionContrasenas
{
    public partial class EntradaDialog : Window
    {
        public EntradaViewModel Entrada { get; }
        public bool EsNueva { get; }

        private readonly CategoriaService _catService = new();
        private bool _mostrandoPass = false;

        public EntradaDialog(EntradaViewModel? entrada = null)
        {
            InitializeComponent();

            SourceInitialized += (_, _) =>
                TitleBarHelper.Apply(this, ThemeService.Instance.IsDark);

            EsNueva = entrada is null;
            Entrada = entrada is not null
                ? new EntradaViewModel(new EntradaContrasena
                {
                    Id                = entrada.Id,
                    Titulo            = entrada.Titulo,
                    Descripcion       = entrada.Descripcion,
                    Usuario           = entrada.Usuario,
                    Contrasena        = entrada.Contrasena,
                    Nota              = entrada.Nota,
                    CategoriaId       = entrada.CategoriaId,
                    CategoriaNombre   = entrada.CategoriaNombre,
                    FechaCreacion     = entrada.FechaCreacion,
                    FechaModificacion = entrada.FechaModificacion
                })
                : new EntradaViewModel(new Models.EntradaContrasena());

            TxtTituloDialog.Text  = EsNueva ? "Nueva entrada" : "Editar entrada";
            Title                 = TxtTituloDialog.Text;

            CargarCategorias();

            TxtTitulo.Text        = Entrada.Titulo;
            TxtDescripcion.Text   = Entrada.Descripcion;
            TxtUsuario.Text       = Entrada.Usuario;
            PbContrasena.Password = Entrada.Contrasena;
            TxtNota.Text          = Entrada.Nota;

            // Seleccionar categoría actual
            if (Entrada.CategoriaId.HasValue)
                CmbCategoria.SelectedValue = Entrada.CategoriaId.Value;

            Loaded += (_, _) => TxtTitulo.Focus();
        }

        // ── Cargar/recargar categorías ─────────────────────────────────────
        private void CargarCategorias()
        {
            int? selId = CmbCategoria.SelectedValue as int?;
            CmbCategoria.ItemsSource   = _catService.Cargar();
            CmbCategoria.DisplayMemberPath = "Nombre";
            CmbCategoria.SelectedValuePath = "Id";
            if (selId.HasValue)
                CmbCategoria.SelectedValue = selId.Value;
        }

        // ── Añadir nueva categoría ─────────────────────────────────────────
        private void BtnNuevaCategoria_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new NuevaCategoriaDialog { Owner = this };
            if (dlg.ShowDialog() == true && !string.IsNullOrWhiteSpace(dlg.NombreCategoria))
            {
                var nueva = _catService.Añadir(dlg.NombreCategoria);
                CargarCategorias();
                CmbCategoria.SelectedValue = nueva.Id;
            }
        }

        // ── Guardar ────────────────────────────────────────────────────────
        private void BtnGuardar_Click(object sender, RoutedEventArgs e)
        {
            ErrTitulo.Visibility     = Visibility.Collapsed;
            ErrUsuario.Visibility    = Visibility.Collapsed;
            ErrContrasena.Visibility = Visibility.Collapsed;

            bool ok = true;

            if (string.IsNullOrWhiteSpace(TxtTitulo.Text))
            { ErrTitulo.Text = "El título es obligatorio."; ErrTitulo.Visibility = Visibility.Visible; ok = false; }

            if (string.IsNullOrWhiteSpace(TxtUsuario.Text))
            { ErrUsuario.Text = "El usuario es obligatorio."; ErrUsuario.Visibility = Visibility.Visible; ok = false; }

            string pass = ObtenerContrasena();
            if (string.IsNullOrEmpty(pass))
            { ErrContrasena.Text = "La contraseña es obligatoria."; ErrContrasena.Visibility = Visibility.Visible; ok = false; }

            if (!ok) return;

            Entrada.Titulo      = TxtTitulo.Text.Trim();
            Entrada.Descripcion = TxtDescripcion.Text.Trim();
            Entrada.Usuario     = TxtUsuario.Text.Trim();
            Entrada.Contrasena  = pass;
            Entrada.Nota        = TxtNota.Text.Trim();

            var catSeleccionada = CmbCategoria.SelectedItem as Categoria;
            Entrada.CategoriaId     = catSeleccionada?.Id;
            Entrada.CategoriaNombre = catSeleccionada?.Nombre ?? string.Empty;

            DialogResult = true;
            Close();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        { DialogResult = false; Close(); }

        // ── Toggle ojo ─────────────────────────────────────────────────────
        private void BtnOjoDialog_Click(object sender, RoutedEventArgs e)
        {
            _mostrandoPass = !_mostrandoPass;
            if (_mostrandoPass)
            {
                TxtContrasenaVisible.Text = PbContrasena.Password;
                TxtContrasenaVisible.Visibility = Visibility.Visible;
                PbContrasena.Visibility = Visibility.Collapsed;
                OjoAbierto.Visibility = Visibility.Collapsed;
                OjoCerrado.Visibility = Visibility.Visible;
                TxtContrasenaVisible.Focus();
                TxtContrasenaVisible.CaretIndex = TxtContrasenaVisible.Text.Length;
            }
            else
            {
                PbContrasena.Password = TxtContrasenaVisible.Text;
                PbContrasena.Visibility = Visibility.Visible;
                TxtContrasenaVisible.Visibility = Visibility.Collapsed;
                OjoAbierto.Visibility = Visibility.Visible;
                OjoCerrado.Visibility = Visibility.Collapsed;
                PbContrasena.Focus();
            }
        }

        private void BtnCopiarUsuario_Click(object sender, RoutedEventArgs e)
        { if (!string.IsNullOrEmpty(TxtUsuario.Text)) Clipboard.SetText(TxtUsuario.Text); }

        private void BtnCopiarContrasena_Click(object sender, RoutedEventArgs e)
        { string p = ObtenerContrasena(); if (!string.IsNullOrEmpty(p)) Clipboard.SetText(p); }

        private string ObtenerContrasena() =>
            _mostrandoPass ? TxtContrasenaVisible.Text : PbContrasena.Password;
    }
}
