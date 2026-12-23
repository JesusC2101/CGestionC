using System.Threading.Tasks;
using System.Windows;
using GestionContrasenas.Services;

namespace GestionContrasenas
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            ThemeService.Instance.Apply();

            var login = new LoginWindow();
            login.Show();

            // Comprobar actualizaciones en background sin bloquear la UI
            _ = ComprobarActualizacionesAsync(login);
        }

        private static async Task ComprobarActualizacionesAsync(Window owner)
        {
            // Esperamos 2 s para que la ventana esté completamente visible
            await Task.Delay(2000);

            var result = await UpdateService.ComprobarAsync();

            if (!result.HayActualizacion) return;

            // Volvemos al hilo UI para mostrar el diálogo
            owner.Dispatcher.Invoke(() =>
            {
                var dlg = new UpdateDialog(result) { Owner = owner };
                dlg.ShowDialog();
            });
        }
    }
}
