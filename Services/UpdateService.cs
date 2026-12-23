using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace GestionContrasenas.Services
{
    public class UpdateResult
    {
        public bool   HayActualizacion { get; init; }
        public string VersionActual    { get; init; } = string.Empty;
        public string VersionNueva     { get; init; } = string.Empty;
        public string UrlInstalador    { get; init; } = string.Empty;
        public string UrlRelease       { get; init; } = string.Empty;
        public string Notas            { get; init; } = string.Empty;
        public string Error            { get; init; } = string.Empty;
    }

    public class UpdateService
    {
        private const string ApiUrl =
            "https://api.github.com/repos/JesusC2101/CGestionC/releases/latest";

        // Nombre exacto del asset instalador en el release de GitHub
        private const string NombreInstalador = "GestionContrasenas-Setup.exe";

        private static readonly HttpClient _http = new();

        static UpdateService()
        {
            _http.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("GestionContrasenas", ObtenerVersionLocal()));
            _http.Timeout = TimeSpan.FromSeconds(15);
        }

        // ── Comprobar versión ──────────────────────────────────────────────
        public static async Task<UpdateResult> ComprobarAsync()
        {
            string vLocal = ObtenerVersionLocal();
            try
            {
                var response = await _http.GetAsync(ApiUrl);

                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return Err(vLocal, "No hay releases publicados en el repositorio.");

                response.EnsureSuccessStatusCode();

                using var doc  = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                var root = doc.RootElement;

                string tag     = root.GetProperty("tag_name").GetString() ?? string.Empty;
                string vRemota = tag.TrimStart('v');
                string urlHtml = root.TryGetProperty("html_url", out var u) ? u.GetString() ?? "" : "";
                string notas   = root.TryGetProperty("body",     out var b) ? b.GetString() ?? "" : "";

                // Buscar el asset instalador entre los assets del release
                string urlInstalador = string.Empty;
                if (root.TryGetProperty("assets", out var assets))
                {
                    foreach (var asset in assets.EnumerateArray())
                    {
                        string nombre = asset.TryGetProperty("name", out var n) ? n.GetString() ?? "" : "";
                        if (string.Equals(nombre, NombreInstalador, StringComparison.OrdinalIgnoreCase))
                        {
                            urlInstalador = asset.TryGetProperty("browser_download_url", out var d)
                                ? d.GetString() ?? "" : "";
                            break;
                        }
                    }
                }

                return new UpdateResult
                {
                    HayActualizacion = EsMasReciente(vRemota, vLocal),
                    VersionActual    = vLocal,
                    VersionNueva     = vRemota,
                    UrlInstalador    = urlInstalador,
                    UrlRelease       = urlHtml,
                    Notas            = notas
                };
            }
            catch (TaskCanceledException)
            {
                return Err(vLocal, "La comprobación tardó demasiado (timeout).");
            }
            catch (Exception ex)
            {
                return Err(vLocal, $"No se pudo comprobar actualizaciones: {ex.Message}");
            }
        }

        // ── Descargar instalador con progreso ──────────────────────────────
        public static async Task<string> DescargarInstaladorAsync(
            string url,
            IProgress<int> progreso,
            CancellationToken ct)
        {
            string destino = Path.Combine(Path.GetTempPath(), NombreInstalador);

            // HttpClient sin timeout para descarga larga
            using var cliente = new HttpClient();
            cliente.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("GestionContrasenas", ObtenerVersionLocal()));

            using var response = await cliente.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
            response.EnsureSuccessStatusCode();

            long total = response.Content.Headers.ContentLength ?? -1;
            long leido = 0;
            byte[] buffer = new byte[81920]; // 80 KB

            await using var origen  = await response.Content.ReadAsStreamAsync(ct);
            await using var archivo = File.Create(destino);

            int n;
            while ((n = await origen.ReadAsync(buffer, ct)) > 0)
            {
                await archivo.WriteAsync(buffer.AsMemory(0, n), ct);
                leido += n;
                if (total > 0)
                    progreso.Report((int)(leido * 100 / total));
            }

            progreso.Report(100);
            return destino;
        }

        // ── Helpers ────────────────────────────────────────────────────────
        public static string ObtenerVersionLocal()
        {
            var v = Assembly.GetExecutingAssembly().GetName().Version;
            return v is not null ? $"{v.Major}.{v.Minor}.{v.Build}" : "1.0.0";
        }

        private static bool EsMasReciente(string remota, string local)
        {
            if (Version.TryParse(Normalizar(remota), out var vR) &&
                Version.TryParse(Normalizar(local),  out var vL))
                return vR > vL;
            return string.Compare(remota, local, StringComparison.Ordinal) > 0;
        }

        private static string Normalizar(string v)
            => v.Split('.').Length switch { 1 => $"{v}.0.0", 2 => $"{v}.0", _ => v };

        private static UpdateResult Err(string vLocal, string msg)
            => new() { VersionActual = vLocal, Error = msg };
    }
}
