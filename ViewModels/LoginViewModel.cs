using System;
using GestionContrasenas.Services;

namespace GestionContrasenas.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService = new();

        // ── Modo: login o registro inicial ─────────────────────────────────
        public bool EsRegistro => !_authService.ExisteCredencial();
        public string Titulo => EsRegistro ? "Crear acceso" : "Iniciar sesión";
        public string BotonTexto => EsRegistro ? "Crear cuenta" : "Entrar";

        // ── Campos ─────────────────────────────────────────────────────────
        private string _usuario = string.Empty;
        public string Usuario
        {
            get => _usuario;
            set { Set(ref _usuario, value); LimpiarError(); }
        }

        private string _mensajeError = string.Empty;
        public string MensajeError
        {
            get => _mensajeError;
            set { Set(ref _mensajeError, value); OnPropertyChanged(nameof(HayError)); }
        }

        public bool HayError => !string.IsNullOrEmpty(_mensajeError);

        // ── Eventos ────────────────────────────────────────────────────────
        public event Action? LoginExitoso;

        // ── Comandos ───────────────────────────────────────────────────────
        public RelayCommand AccederCmd { get; }

        public LoginViewModel()
        {
            AccederCmd = new RelayCommand(_ => Acceder());
        }

        // La contraseña se pasa desde el code-behind (PasswordBox no es bindeable por seguridad)
        public void Acceder(string contrasena = "")
        {
            LimpiarError();

            if (string.IsNullOrWhiteSpace(Usuario))
            {
                MensajeError = "El usuario no puede estar vacío.";
                return;
            }
            if (string.IsNullOrEmpty(contrasena))
            {
                MensajeError = "Introduce la contraseña.";
                return;
            }

            if (EsRegistro)
            {
                if (contrasena.Length < 4)
                {
                    MensajeError = "La contraseña debe tener al menos 4 caracteres.";
                    return;
                }
                _authService.Registrar(Usuario, contrasena);
                LoginExitoso?.Invoke();
            }
            else
            {
                if (_authService.Validar(Usuario, contrasena))
                    LoginExitoso?.Invoke();
                else
                    MensajeError = "Usuario o contraseña incorrectos.";
            }
        }

        private void LimpiarError() => MensajeError = string.Empty;
    }
}
