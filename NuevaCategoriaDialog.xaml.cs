using System.Windows;
using System.Windows.Input;
using GestionContrasenas.Helpers;
using GestionContrasenas.Services;

namespace GestionContrasenas
{
    public partial class NuevaCategoriaDialog : Window
    {
        public string NombreCategoria { get; private set; } = string.Empty;

        public NuevaCategoriaDialog()
        {
            InitializeComponent();
            SourceInitialized += (_, _) =>
                TitleBarHelper.Apply(this, ThemeService.Instance.IsDark);
            Loaded += (_, _) => TxtNombre.Focus();
        }

        private void BtnAnadir_Click(object sender, RoutedEventArgs e) => Confirmar();
        private void BtnCancelar_Click(object sender, RoutedEventArgs e) { DialogResult = false; Close(); }
        private void TxtNombre_KeyDown(object sender, KeyEventArgs e) { if (e.Key == Key.Enter) Confirmar(); }

        private void Confirmar()
        {
            if (string.IsNullOrWhiteSpace(TxtNombre.Text))
            {
                ErrNombre.Text = "El nombre no puede estar vacío.";
                ErrNombre.Visibility = Visibility.Visible;
                return;
            }
            NombreCategoria = TxtNombre.Text.Trim();
            DialogResult = true;
            Close();
        }
    }
}
