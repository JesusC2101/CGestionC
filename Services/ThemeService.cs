using System;
using System.IO;
using System.Windows;

namespace GestionContrasenas.Services
{
    public class ThemeService
    {
        private static ThemeService? _instance;
        public static ThemeService Instance => _instance ??= new ThemeService();

        private readonly string _prefFile;
        private bool _isDark = true;

        public bool IsDark => _isDark;

        private ThemeService()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "PassVault");
            Directory.CreateDirectory(folder);
            _prefFile = Path.Combine(folder, "theme.txt");

            // Leer preferencia guardada (si existe)
            if (File.Exists(_prefFile))
            {
                string saved = File.ReadAllText(_prefFile).Trim();
                _isDark = saved != "light";
            }
        }

        public void Apply()
        {
            var dicts = Application.Current.Resources.MergedDictionaries;

            // Quitar el tema anterior
            for (int i = dicts.Count - 1; i >= 0; i--)
            {
                var src = dicts[i].Source?.OriginalString ?? "";
                if (src.Contains("Dark.xaml") || src.Contains("Light.xaml"))
                    dicts.RemoveAt(i);
            }

            // Añadir el nuevo
            string uri = _isDark
                ? "pack://application:,,,/Themes/Dark.xaml"
                : "pack://application:,,,/Themes/Light.xaml";

            dicts.Add(new ResourceDictionary { Source = new Uri(uri) });
        }

        public void Toggle()
        {
            _isDark = !_isDark;
            File.WriteAllText(_prefFile, _isDark ? "dark" : "light");
            Apply();
        }
    }
}
