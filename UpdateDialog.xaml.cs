using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using GestionContrasenas.Helpers;
using GestionContrasenas.Services;

namespace GestionContrasenas
{
    public partial class UpdateDialog : Window
    {
        private readonly UpdateResult _result;
        private CancellationTokenSource? _cts;

        public UpdateDialog(UpdateResult result)
        {
            InitializeComponent();

            SourceInitialized += (_, _) =>
                TitleBarHelper.Apply(this, ThemeService.Instance.IsDark);

            _result = result;

            TxtVersionActual.Text = $"v{result.VersionActual}";
            TxtVersionNueva.Text  = $"v{result.VersionNueva}";
            TxtNotas.Text = string.IsNullOrWhiteSpace(result.Notas)
                ? "Sin notas de versión."
                : result.Notas;

            // Si no hay URL de instalador en el release, deshabilitar botón
            if (string.IsNullOrEmpty(result.UrlInstalador))
            {
                BtnActualizar.IsEnabled = false;
                BtnActualizar.ToolTip   = "El instalador no está disponible en este release.";
            }
        }

        // ── Actualizar ahora ───────────────────────────────────────────────
        private async void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            BtnActualizar.IsEnabled = false;
            BtnDespues.IsEnabled    = false;
            PanelProgreso.Visibility = Visibility.Visible;
            TxtEstado.Text = "Descargando…";

            _cts = new CancellationTokenSource();

            var progreso = new Progress<int>(p =>
            {
                TxtPorcentaje.Text = $"{p} %";

                // Animar la barra: calcular ancho proporcional al contenedor
                double anchoTotal = BarraProgreso.Parent is FrameworkElement padre
                    ? padre.ActualWidth : 400;
                BarraProgreso.Width = anchoTotal * p / 100.0;
            });

            try
            {
                string rutaInstalador = await UpdateService.DescargarInstaladorAsync(
                    _result.UrlInstalador, progreso, _cts.Token);

                TxtEstado.Text     = "Instalando…";
                TxtPorcentaje.Text = "";

                // Lanzar instalador y cerrar la app
                Process.Start(new ProcessStartInfo(rutaInstalador)
                {
                    UseShellExecute = true,
                    Verb            = "runas"   // solicitar elevación si la necesita
                });

                Application.Current.Shutdown();
            }
            catch (OperationCanceledException)
            {
                TxtEstado.Text = "Descarga cancelada.";
                BtnDespues.IsEnabled = true;
            }
            catch (Exception ex)
            {
                TxtEstado.Text     = $"Error: {ex.Message}";
                TxtPorcentaje.Text = "";
                BtnDespues.IsEnabled = true;

                // Ofrecer abrir GitHub como alternativa
                var r = MessageBox.Show(
                    "No se pudo descargar el instalador automáticamente.\n\n" +
                    "¿Quieres abrir la página de descarga en GitHub?",
                    "Error en la descarga",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (r == MessageBoxResult.Yes && !string.IsNullOrEmpty(_result.UrlRelease))
                    Process.Start(new ProcessStartInfo(_result.UrlRelease) { UseShellExecute = true });
            }
        }

        // ── Ahora no ───────────────────────────────────────────────────────
        private void BtnDespues_Click(object sender, RoutedEventArgs e)
        {
            _cts?.Cancel();
            Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            _cts?.Cancel();
            base.OnClosed(e);
        }
    }
}
