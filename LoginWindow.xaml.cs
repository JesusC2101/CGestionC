using System.Windows;
using System.Windows.Input;
using GestionContrasenas.Helpers;
using GestionContrasenas.Services;
using GestionContrasenas.ViewModels;

namespace GestionContrasenas
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _vm;
        private bool _mostrandoPassword = false;

        public LoginWindow()
        {
            InitializeComponent();
            _vm = new LoginViewModel();
            DataContext = _vm;

            _vm.LoginExitoso += () =>
            {
                var main = new MainWindow();
                main.Show();
                Close();
            };

            // Aplicar color de barra de título cuando la ventana tenga handle
            SourceInitialized += (_, _) =>
                TitleBarHelper.Apply(this, ThemeService.Instance.IsDark);

            Loaded += (_, _) => TxtUsuario.Focus();
        }

        private void BtnAcceder_Click(object sender, RoutedEventArgs e)
            => _vm.Acceder(ObtenerContrasena());

        private void PbPassword_KeyDown(object sender, KeyEventArgs e)
        { if (e.Key == Key.Enter) _vm.Acceder(PbPassword.Password); }

        private void TxtPasswordVisible_KeyDown(object sender, KeyEventArgs e)
        { if (e.Key == Key.Enter) _vm.Acceder(TxtPasswordVisible.Text); }

        private void BtnOjo_Click(object sender, RoutedEventArgs e)
        {
            _mostrandoPassword = !_mostrandoPassword;
            if (_mostrandoPassword)
            {
                TxtPasswordVisible.Text       = PbPassword.Password;
                TxtPasswordVisible.Visibility = Visibility.Visible;
                PbPassword.Visibility         = Visibility.Collapsed;
                IconoOjoAbierto.Visibility    = Visibility.Collapsed;
                IconoOjoCerrado.Visibility    = Visibility.Visible;
                TxtPasswordVisible.Focus();
                TxtPasswordVisible.CaretIndex = TxtPasswordVisible.Text.Length;
            }
            else
            {
                PbPassword.Password           = TxtPasswordVisible.Text;
                PbPassword.Visibility         = Visibility.Visible;
                TxtPasswordVisible.Visibility = Visibility.Collapsed;
                IconoOjoAbierto.Visibility    = Visibility.Visible;
                IconoOjoCerrado.Visibility    = Visibility.Collapsed;
                PbPassword.Focus();
            }
        }

        private string ObtenerContrasena() =>
            _mostrandoPassword ? TxtPasswordVisible.Text : PbPassword.Password;
    }
}
