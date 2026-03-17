# Proyecto Navegatior - .NET MAUI

Este es un proyecto de aplicación móvil desarrollado con **.NET MAUI (Multi-platform App UI)**. La aplicación demuestra los conceptos básicos de navegación entre páginas y el manejo de eventos en una interfaz de usuario moderna.

## 🚀 Propósito y Funcionalidad

El proyecto tiene como objetivo principal servir como base o ejemplo práctico para:
- **Navegación con AppShell:** Uso de rutas para moverse entre diferentes secciones de la aplicación.
- **Manejo de Estados:** Implementación de un contador interactivo.
- **Diseño Multiplataforma:** Configuración para ejecutarse en Android, iOS, Windows y MacCatalyst.

### Características Principales:
- **Página Principal (MainPage):** Contiene un contador de clics y un botón para navegar a la página de detalles.
- **Página de Detalles (DetallesPage):** Muestra información adicional y permite regresar a la pantalla anterior mediante navegación por stack.

## 🛠️ Requisitos de Instalación

Para ejecutar este proyecto, necesitarás tener instalado lo siguiente:

1. **Visual Studio 2022** (versión 17.12 o superior preferiblemente).
2. **Carga de trabajo de .NET MAUI:** Asegúrate de seleccionar ".NET Multi-platform App UI development" en el instalador de Visual Studio.
3. **SDK de .NET 10.0:** El proyecto está configurado para utilizar la versión más reciente de .NET.

## 💻 Cómo Probar el Proyecto

Sigue estos pasos para compilar y ejecutar la aplicación:

1. **Clonar o descargar el repositorio:** Asegúrate de tener todos los archivos en tu máquina local.
2. **Abrir la solución:** Localiza el archivo `Navegatior.slnx` dentro de la carpeta `proyecto/Navegatior/` y ábrelo con Visual Studio.
3. **Restaurar paquetes NuGet:** Visual Studio debería hacerlo automáticamente, pero puedes forzarlo haciendo clic derecho en la solución y seleccionando "Restore NuGet Packages".
4. **Seleccionar el dispositivo de destino:** 
   - En la barra de herramientas de Visual Studio, elige el framework (ej. `net10.0-android` o `net10.0-windows`).
   - Selecciona un emulador (Android) o "Windows Machine".
5. **Ejecutar:** Presiona `F5` o el botón de "Start" para iniciar la depuración.

## 📂 Estructura del Proyecto

- `MainPage.xaml`: Interfaz de usuario de la pantalla de inicio.
- `DetallesPage.xaml`: Interfaz de la pantalla secundaria.
- `AppShell.xaml`: Configuración de la estructura de navegación de la app.
- `Resources/`: Contiene fuentes personalizadas (`ArchivoBlack`, `OpenSans`), imágenes y estilos globales.

---
*Nota: Este proyecto ha sido configurado para excluir archivos de documentación personal (.docx, .pdf) mediante el archivo `.gitignore`.*
