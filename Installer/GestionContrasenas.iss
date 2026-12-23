; ============================================================
;  Gestión de Contraseñas — Script de instalación Inno Setup
;  Genera: GestionContrasenas-Setup.exe
;  Autor:  JMCJ  |  © 2026
; ============================================================

#define AppName      "Gestión de Contraseñas"
#define AppVersion   "1.1.0"
#define AppPublisher "JMCJ"
#define AppURL       "https://github.com/JesusC2101/CGestionC"
#define AppExeName   "GestionContrasenas.exe"
#define SourceDir    "..\publish"
#define IconFile     "..\Assets\candado.ico"

[Setup]
; ── Identidad ──────────────────────────────────────────────
AppId={{A3F7B2C1-4D58-4E9A-B016-2F8C3D7E1A05}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} v{#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppURL}
AppSupportURL={#AppURL}
AppUpdatesURL={#AppURL}/releases

; ── Instalación ────────────────────────────────────────────
DefaultDirName=C:\JMCJ Software\{#AppName}
DefaultGroupName={#AppName}
AllowNoIcons=yes
OutputDir=..\Installer\Output
OutputBaseFilename=GestionContrasenas-Setup
SetupIconFile={#IconFile}
Compression=lzma2/ultra64
SolidCompression=yes
WizardStyle=modern

; ── Requisitos mínimos ─────────────────────────────────────
MinVersion=10.0
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

; ── Metadatos del ejecutable generado ──────────────────────
VersionInfoVersion={#AppVersion}.0
VersionInfoCompany={#AppPublisher}
VersionInfoDescription={#AppName} Installer
VersionInfoCopyright=© 2026 {#AppPublisher}
VersionInfoProductName={#AppName}
VersionInfoProductVersion={#AppVersion}

; ── UAC: pedir elevación ───────────────────────────────────
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"

[Tasks]
Name: "desktopicon";   Description: "Crear icono en el &Escritorio";      GroupDescription: "Iconos adicionales:"
Name: "quicklaunch";   Description: "Crear icono en la barra de &tareas"; GroupDescription: "Iconos adicionales:"; Flags: unchecked

[Files]
; Ejecutable principal (self-contained, un único .exe)
Source: "{#SourceDir}\{#AppExeName}"; DestDir: "{app}"; Flags: ignoreversion

; Icono
Source: "{#IconFile}"; DestDir: "{app}"; Flags: ignoreversion

; Historial de cambios
Source: "..\CHANGELOG.md"; DestDir: "{app}"; DestName: "Cambios.txt"; Flags: ignoreversion isreadme

[Icons]
; Menú Inicio
Name: "{group}\{#AppName}";           Filename: "{app}\{#AppExeName}"; IconFilename: "{app}\candado.ico"
Name: "{group}\Desinstalar {#AppName}"; Filename: "{uninstallexe}"

; Escritorio (opcional)
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; IconFilename: "{app}\candado.ico"; Tasks: desktopicon

; Barra de tareas (opcional)
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: quicklaunch

[Run]
; Ofrecer ejecutar la app al terminar la instalación
Filename: "{app}\{#AppExeName}"; Description: "Iniciar {#AppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Limpiar archivos que la app crea en la carpeta de instalación
Type: filesandordirs; Name: "{app}"

[Code]
// Cerrar la app si está en ejecución antes de instalar/actualizar
function InitializeSetup(): Boolean;
var
  ResultCode: Integer;
begin
  // Intentar cerrar el proceso si está corriendo
  Exec('taskkill.exe', '/F /IM {#AppExeName}', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  Result := True;
end;
