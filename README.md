# MásIdentity - Sistema de Autenticación y Autorización

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?logo=dotnet)](https://docs.microsoft.com/aspnet/core)
[![Identity](https://img.shields.io/badge/ASP.NET%20Core-Identity-512BD4?logo=dotnet)](https://docs.microsoft.com/aspnet/core/security/authentication/identity)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4?logo=dotnet)](https://docs.microsoft.com/ef/core/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/sql-server)
[![C#](https://img.shields.io/badge/C%23-12.0-239120?logo=csharp&logoColor=white)](https://docs.microsoft.com/dotnet/csharp/)
[![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![Font Awesome](https://img.shields.io/badge/Font%20Awesome-6.4-528DD7?logo=fontawesome&logoColor=white)](https://fontawesome.com/)

---

## Descripción del Proyecto

**MásIdentity** es una aplicación web desarrollada en **ASP.NET Core MVC** que implementa un sistema completo de autenticación y autorización utilizando **ASP.NET Core Identity**. El proyecto sirve como plantilla base y referencia educativa para implementar funcionalidades de seguridad robustas en aplicaciones .NET.

El sistema incluye todas las funcionalidades esenciales de gestión de usuarios, desde el registro básico hasta características avanzadas como autenticación de dos factores (2FA), login social con proveedores externos y un sistema granular de permisos basado en Claims.

---

## Características Principales

### Autenticación
- **Registro de usuarios** con validación completa de datos
- **Inicio de sesión** con opción "Recordar sesión"
- **Confirmación de email** mediante tokens seguros
- **Recuperación de contraseña** con enlace de restablecimiento
- **Cambio de contraseña** desde el perfil de usuario
- **Cierre de sesión** seguro

### Login Social (OAuth 2.0)
- **Facebook** - Autenticación con cuenta de Facebook
- **Google** - Autenticación con cuenta de Google
- Vinculación automática de cuentas externas

### Autenticación de Dos Factores (2FA)
- Configuración mediante **aplicaciones autenticadoras** (Google Authenticator, Microsoft Authenticator)
- Generación de **código QR** para configuración rápida
- **Códigos de recuperación** de un solo uso
- Opción de **recordar dispositivo** de confianza
- Administración completa (activar/desactivar/regenerar códigos)

### Gestión de Usuarios
- **Listado completo** de usuarios registrados
- **Edición de perfil** y datos personales
- **Bloqueo/Desbloqueo** de cuentas de usuario
- Visualización de estado de cuenta

### Sistema de Roles
- **CRUD completo** de roles (Crear, Leer, Actualizar, Eliminar)
- **Asignación múltiple** de roles a usuarios
- Rol de **Administrador** protegido contra modificaciones
- Panel de administración exclusivo para roles administrativos

### Sistema de Claims (Permisos Granulares)
- Definición de **claims personalizados** del sistema
- **Asignación de claims** a usuarios individuales
- **Políticas de autorización** basadas en claims
- Demostración práctica con acciones protegidas:
  - `Permiso.Crear`
  - `Permiso.Editar`
  - `Permiso.Eliminar`
  - `Plan.Premium`

### Perfil de Usuario
- Edición de información personal
- Gestión de datos de contacto y ubicación
- Cambio de contraseña seguro

---

## Tecnologías Utilizadas

### Backend
| Tecnología | Versión | Descripción |
|------------|---------|-------------|
| **.NET** | 10.0 | Framework de desarrollo principal |
| **ASP.NET Core MVC** | 10.0 | Patrón arquitectónico Model-View-Controller |
| **ASP.NET Core Identity** | 10.0 | Sistema de autenticación y autorización |
| **Entity Framework Core** | 10.0.3 | ORM para acceso a datos |
| **C#** | 12.0 | Lenguaje de programación |

### Base de Datos
| Tecnología | Descripción |
|------------|-------------|
| **SQL Server** | Sistema gestor de base de datos relacional |
| **EF Core Migrations** | Gestión de esquema de base de datos |

### Frontend
| Tecnología | Versión | Descripción |
|------------|---------|-------------|
| **Bootstrap** | 5.3 | Framework CSS responsivo |
| **Font Awesome** | 6.4 | Biblioteca de iconos |
| **HTML5/CSS3** | - | Estructura y estilos |
| **JavaScript** | ES6+ | Interactividad del cliente |
| **jQuery** | 3.x | Biblioteca JavaScript |
| **jQuery Validation** | - | Validación de formularios |

### Paquetes NuGet
```
Microsoft.AspNetCore.Authentication.Facebook (10.0.3)
Microsoft.AspNetCore.Authentication.Google (10.0.3)
Microsoft.AspNetCore.Identity.EntityFrameworkCore (10.0.3)
Microsoft.EntityFrameworkCore (10.0.3)
Microsoft.EntityFrameworkCore.SqlServer (10.0.3)
Microsoft.EntityFrameworkCore.Tools (10.0.3)
QRCoder (1.7.0)
DotNetEnv (para variables de entorno)
```

### Herramientas de Desarrollo
- **Visual Studio 2022** - IDE principal
- **SQL Server Management Studio (SSMS)** - Gestión de base de datos
- **Git/GitHub** - Control de versiones

---

## Arquitectura del Proyecto

El proyecto sigue el patrón **MVC (Model-View-Controller)** con una estructura organizada por responsabilidades:

```
MásIdentity/
│
├── 📂 Controllers/
│   ├── AccountController.cs       # Autenticación, registro, 2FA, login externo
│   ├── ClaimsDemoController.cs    # Demostración de autorización por claims
│   ├── HomeController.cs          # Páginas principales
│   ├── ProfileController.cs       # Gestión de perfil de usuario
│   ├── RolesController.cs         # CRUD de roles (Admin)
│   └── UsuariosController.cs      # Gestión de usuarios (Admin)
│
├── 📂 Datos/
│   ├── ApplicationDbContext.cs    # Contexto de Entity Framework
│   ├── ClaimSistema.cs            # Definición de claims del sistema
│   ├── IdentitySeeder.cs          # Seed de roles iniciales
│   └── 📂 Migrations/             # Migraciones de EF Core
│
├── 📂 Models/
│   ├── AppUsuarios.cs             # Modelo de usuario extendido
│   ├── EmailSettings.cs           # Configuración de email
│   ├── *ViewModel.cs              # ViewModels para vistas
│   └── ...
│
├── 📂 Services/
│   ├── IEmailSender.cs            # Interfaz de servicio de email
│   └── EmailSender.cs             # Implementación con SMTP
│
├── 📂 Views/
│   ├── 📂 Account/                # Vistas de autenticación
│   ├── 📂 ClaimsDemo/             # Vistas de demostración
│   ├── 📂 Home/                   # Páginas principales
│   ├── 📂 Profile/                # Vistas de perfil
│   ├── 📂 Roles/                  # Vistas de gestión de roles
│   ├── 📂 Shared/                 # Layouts y partials
│   └── 📂 Usuarios/               # Vistas de gestión de usuarios
│
├── 📂 Properties/
│   └── launchSettings.json        # Configuración de ejecución
│
├── Program.cs                     # Punto de entrada y configuración
├── appsettings.json               # Configuración de la aplicación
├── .env.example                   # Plantilla de variables de entorno
└── MásIdentity.csproj             # Archivo de proyecto
```

---

## 📋 Requisitos Previos

Antes de instalar el proyecto, asegúrate de tener instalado:

- **Windows 10/11** (recomendado) o Linux/macOS
- **Visual Studio 2022** (Community, Professional o Enterprise)
  - Workload: ASP.NET and web development
  - Workload: .NET desktop development
- **.NET SDK 10.0** o superior
- **SQL Server 2019** o superior (Express/Developer/Standard)
- **SQL Server Management Studio (SSMS)** (opcional, recomendado)
- **Git** para control de versiones

---

## Instalación

### 1. Clonar el Repositorio

```bash
git clone https://github.com/tu-usuario/MasIdentity.git
cd MasIdentity
```

### 2. Configurar Variables de Entorno

Crea un archivo `.env` en la raíz del proyecto basándote en `.env.example`:

```bash
cp MásIdentity/.env.example MásIdentity/.env
```

Edita el archivo `.env` con tus credenciales:

```env
# Configuración de Base de Datos
CONNECTION_STRING="Server=TU_SERVIDOR;Database=MasIdentityDB;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True;"

# Autenticación de Facebook (Opcional)
FACEBOOK_APP_ID="tu_facebook_app_id"
FACEBOOK_APP_SECRET="tu_facebook_app_secret"

# Autenticación de Google (Opcional)
GOOGLE_CLIENT_ID="tu_google_client_id"
GOOGLE_CLIENT_SECRET="tu_google_client_secret"

# Configuración de Email (SMTP)
EmailSettings__Host="smtp.ejemplo.com"
EmailSettings__Port="587"
EmailSettings__EnableSSL="true"
EmailSettings__Username="tu@email.com"
EmailSettings__Password="tu_password"
EmailSettings__SenderName="MásIdentity"
```

### 3. Restaurar Paquetes NuGet

```bash
dotnet restore
```

O desde Visual Studio: clic derecho en la solución → `Restaurar paquetes NuGet`

### 4. Aplicar Migraciones de Base de Datos

```bash
cd MásIdentity
dotnet ef database update
```

O desde la Consola del Administrador de Paquetes en Visual Studio:
```powershell
Update-Database
```

### 5. Ejecutar la Aplicación

```bash
dotnet run
```

O presiona `F5` en Visual Studio.

La aplicación estará disponible en:
- **HTTPS:** `https://localhost:7140`
- **HTTP:** `http://localhost:5110`

---

## Configuración de Proveedores Externos

### Facebook Login

1. Ve a [Facebook Developers](https://developers.facebook.com/)
2. Crea una nueva aplicación
3. Configura el producto "Facebook Login"
4. Agrega la URL de callback: `https://localhost:7140/signin-facebook`
5. Copia el **App ID** y **App Secret** al archivo `.env`

### Google Login

1. Ve a [Google Cloud Console](https://console.cloud.google.com/)
2. Crea un nuevo proyecto
3. Habilita la API de Google+ o Google Identity
4. Configura las credenciales OAuth 2.0
5. Agrega la URL de callback: `https://localhost:7140/signin-google`
6. Copia el **Client ID** y **Client Secret** al archivo `.env`

---

## Roles y Permisos

### Roles por Defecto

| Rol | Descripción | Permisos |
|-----|-------------|----------|
| **Administrador** | Acceso total al sistema | Gestión de usuarios, roles, claims |
| **Usuario** | Usuario estándar | Acceso a perfil y funcionalidades básicas |

### Claims Disponibles

| Claim | Descripción |
|-------|-------------|
| `Permiso.Crear` | Permite crear recursos |
| `Permiso.Editar` | Permite editar recursos |
| `Permiso.Eliminar` | Permite eliminar recursos |
| `País.Colombia` | Claim de ejemplo por país |
| `Plan.Premium` | Acceso a funcionalidades premium |

### Políticas de Autorización

```csharp
// Políticas simples
"PuedeCrear"    → Requiere claim "Permiso.Crear"
"PuedeEditar"   → Requiere claim "Permiso.Editar"
"PuedeEliminar" → Requiere claim "Permiso.Eliminar"
"PlanPremium"   → Requiere claim "Plan.Premium"

// Políticas compuestas
"GestorCompleto" → Requiere TODOS: Crear + Editar + Eliminar
"AdminVIP"       → Requiere rol "Administrador" + claim "Plan.Premium"
```

---

## Contribuciones

Las contribuciones son bienvenidas. Para cambios importantes:

1. Haz fork del repositorio
2. Crea una rama para tu feature (`git checkout -b feature/NuevaFuncionalidad`)
3. Commit de tus cambios (`git commit -m 'feat: agregar nueva funcionalidad'`)
4. Push a la rama (`git push origin feature/NuevaFuncionalidad`)
5. Abre un Pull Request

---

## Licencia

Este proyecto fue desarrollado con fines educativos como parte del aprendizaje de **ASP.NET Core Identity** y sistemas de autenticación/autorización en aplicaciones .NET.

**Copyright © 2026** - Mateo Pavoni

---

## Autor

**Mateo Pavoni**
- 📧 Email: mateopavoni905@gmail.com
- 🐙 GitHub: [@mateopavoni](https://github.com/mateopavoni)
