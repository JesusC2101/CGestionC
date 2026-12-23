# Historial de cambios — Gestión de Contraseñas

---

## v1.1.0 — 2026-12-23

### Novedades
- Comprobación automática de actualizaciones al arrancar la app
- Descarga e instalación automática del nuevo instalador desde GitHub Releases
- Diálogo de actualización con barra de progreso de descarga
- Historial de cambios (este archivo) incluido en el instalador

### Mejoras
- Icono de candado en todas las ventanas y en la barra de tareas
- Barra de título adaptada al tema activo (oscuro/claro) mediante DWM
- ComboBox de categorías con el mismo estilo que el resto de campos
- Copyright © 2026 JMCJ en la pantalla de login y en el pie de la ventana principal
- Ventana principal más grande y redimensionable
- Ventana de login más ancha para evitar corte de texto

### Correcciones
- Ruta del ejecutable en el instalador Inno Setup corregida
- Eliminados archivos binarios y temporales del repositorio de GitHub

---

## v1.0.0 — 2026-12-23

### Primera versión oficial
- Pantalla de login con usuario y contraseña (hash SHA-256 + salt)
- Gestión completa de entradas: título, descripción, usuario, contraseña, nota
- Campo tipo/categoría con ComboBox y posibilidad de añadir categorías personalizadas
- Categorías por defecto: Correo, Banco, Aeronáutica, Música, Redes sociales, Trabajo, Otros
- Búsqueda en tiempo real por título, usuario, descripción y nota
- Mostrar/ocultar contraseña con icono de ojo
- Copiar usuario y contraseña al portapapeles
- Modo oscuro (por defecto) y modo claro con cambio instantáneo
- Preferencia de tema persistente entre sesiones
- Base de datos SQLite en %AppData%\PassVault\
- Versión visible en la barra de título
- Icono de candado en indigo
- Copyright © 2026 JMCJ
- Instalador Inno Setup con instalación en C:\JMCJ Software\
