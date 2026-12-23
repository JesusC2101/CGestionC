using System;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;
using GestionContrasenas.Helpers;
using GestionContrasenas.Services;
using GestionContrasenas.ViewModels;

namespace GestionContrasenas
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;

        public MainWindow()
        {
            InitializeComponent();

            // Título con versión
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            string ver  = version is not null
                ? $"{version.Major}.{version.Minor}.{version.Build}"
                : "1.0.0";
            Title = $"Gestión de Contraseñas  v{ver}";

            _vm = new MainViewModel();
            DataContext = _vm;

            _vm.SolicitarDialogo    += AbrirDialogo;
            _vm.MostrarNotificacion += MostrarToast;

            // Barra de título según tema al abrir
            SourceInitialized += (_, _) =>
                TitleBarHelper.Apply(this, ThemeService.Instance.IsDark);

            ActualizarIconoTema();
        }

        // ── Toggle tema ────────────────────────────────────────────────────
        private void BtnToggleTema_Click(object sender, RoutedEventArgs e)
        {
            ThemeService.Instance.Toggle();
            TitleBarHelper.Apply(this, ThemeService.Instance.IsDark);
            ActualizarIconoTema();
        }

        private void ActualizarIconoTema()
        {
            bool isDark = ThemeService.Instance.IsDark;
            IconoSol.Visibility  = isDark ? Visibility.Visible  : Visibility.Collapsed;
            IconoLuna.Visibility = isDark ? Visibility.Collapsed : Visibility.Visible;
        }

        // ── Diálogo ────────────────────────────────────────────────────────
        private void AbrirDialogo(EntradaViewModel? entrada)
        {
            var dialog = new EntradaDialog(entrada) { Owner = this };
            if (dialog.ShowDialog() == true)
            {
                _vm.GuardarEntrada(dialog.Entrada, dialog.EsNueva);
                MostrarToast(dialog.EsNueva ? "Entrada guardada" : "Entrada actualizada");
            }
        }

        // ── Toast ──────────────────────────────────────────────────────────
        private async void MostrarToast(string mensaje)
        {
            ToastText.Text = mensaje;
            ToastBorder.Visibility = Visibility.Visible;

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(200));
            ToastBorder.BeginAnimation(OpacityProperty, fadeIn);

            await Task.Delay(2000);

            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(300));
            fadeOut.Completed += (_, _) => ToastBorder.Visibility = Visibility.Collapsed;
            ToastBorder.BeginAnimation(OpacityProperty, fadeOut);
        }
    }
}
