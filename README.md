# SIGCA

Sistema de Gestión de Crianza de Alpacas. Aplicación de escritorio para llevar el registro de un fondo alpaquero: animales, empadre, parición, sanidad, esquila, economía, alertas y reportes.

## Datos
IESTP Santa Lucía

Carrera profesional: Arquitecturas de plataformas y servicios de tecnologías de información.

Asignatura: Análisis y diseño de sistemas.

Nombre del proyecto: SIGCA- Sistema de Gestion y Control de Alpacas

Autor: Hermilda Bertha Yareta Mamani

Semestre: IV semestre

## Tecnologías

- C# / Windows Forms, .NET 10 (`net10.0-windows`)
- MariaDB / MySQL (XAMPP)
- HeidSQL
- MySqlConnector 3.0.0
- BCrypt.Net-Next 4.0.3 (hash de contraseñas)

## Estructura del repositorio

```
SIGCA-GitHub/
├── src/
│   └── SIGCA/              Proyecto de Visual Studio (SIGCA.csproj y código fuente)
├── database/
│   ├── sigca_estructura.sql   Estructura completa de la BD (sin datos) + usuario admin
│   └── migraciones/
│       └── Actualizacion_BD_v7.sql   Tablas alertas e informacion_fondo (ya incluidas arriba)
├── docs/
│   └── LEEME_v7.txt        Notas de la versión 7
├── .gitignore
└── README.md
```

## Requisitos

- Windows con Visual Studio 2026 (v18) o superior, carga de trabajo **Desarrollo de escritorio con .NET**
- XAMPP con MariaDB/MySQL iniciado (Apache no es necesario)

## Instalación

1. Importa `database/sigca_estructura.sql` (HeidiSQL, phpMyAdmin o consola). Crea la base `sigca` con todas las tablas vacías.
2. Abre `src/SIGCA/SIGCA.csproj` en Visual Studio y espera la restauración de paquetes NuGet.
3. Revisa `src/SIGCA/ConexionBD.cs` (por defecto `localhost:3306`, usuario `root`, sin contraseña).
4. Ejecuta con F5.

## Módulos

- Registro general de alpacas
- Empadre, servicios y evaluaciones
- Parición
- Sanidad
- Esquila
- Economía, ventas de alpacas y ventas de fibra
- Alertas y recordatorios
- Reportes e impresión
- Gestión de usuarios
