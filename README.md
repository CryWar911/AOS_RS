# EcoRAEE UAC

**Desarrollo e Implementación de un Aplicativo Web ASP.NET Core para la Gestión y Sensibilización del Manejo de Residuos de Aparatos Eléctricos y Electrónicos (RAEE) en la Universidad Andina del Cusco**

Arquitectura Orientada a Servicios · Responsabilidad Social – Unidad 03 · Semestre 2026-II

---

## Estructura del repositorio

```
ResponsabilidadSocial/
├── EcoRAEE_UAC/                 Solución de Visual Studio 2022
│   ├── EcoRAEE_UAC.sln
│   ├── EcoRAEE_UAC.slnLaunch    Perfil de inicio "API + Web" para VS 2022
│   ├── docker-compose.yml       Orquestación: MySQL + API + Web
│   ├── EcoRAEE.Shared/          Contrato compartido (DTO, roles, catálogos)
│   ├── EcoRAEE.API/             Servicio REST (EF Core + MySQL + JWT + Swagger)
│   └── EcoRAEE.Web/             Cliente MVC (Bootstrap 5, Chart.js, QuestPDF)
├── BaseDatos/                   Scripts SQL (modelo físico y datos)
├── Evidencias/                  Fotos, actas y capturas de las actividades
└── Documentos/                  Informe final y manual de usuario
```

## Arquitectura

```
 Navegador ──► EcoRAEE.Web (MVC) ──HTTP/JSON + JWT──► EcoRAEE.API (REST) ──EF Core──► MySQL 8
                     │                                        │
                     └──────────── EcoRAEE.Shared ────────────┘
                              (contrato de datos)
```

| Capa | Tecnología | Responsabilidad |
|---|---|---|
| Presentación | ASP.NET Core MVC .NET 8, Bootstrap 5, Chart.js | Interfaz, sesión por cookie, gráficos, PDF |
| Servicio | ASP.NET Core Web API .NET 8, JWT, Swagger | Lógica de negocio, validación, seguridad por roles |
| Datos | Entity Framework Core 8 + Pomelo, MySQL 8 | Persistencia, migraciones |
| Contrato | Biblioteca de clases .NET 8 | DTO compartidos entre proveedor y consumidor |
| Infraestructura | Docker Compose | Tres contenedores en una red interna |

## Módulos

1. **Campañas ambientales**: nombre, fecha, lugar, responsable, descripción, estado y meta en kg. Incluye inscripción y asistencia de participantes.
2. **Participantes**: estudiantes, docentes y ciudadanos beneficiarios.
3. **Material educativo**: infografías, videos, PDF y noticias, publicados como enlaces (YouTube / Drive).
4. **Recolección RAEE**: tipo de residuo, cantidad, peso, lugar y fecha.
5. **Reportes**: indicadores de impacto, gráficos y exportación a PDF para RSU.
6. **Actividades de sensibilización**: charlas, talleres, ferias y difusión, con número de personas sensibilizadas y enlace de evidencia.

## Roles

| Rol | Permisos |
|---|---|
| Administrador (Comisión RSU) | Todo, incluida la gestión de usuarios y la eliminación de campañas |
| Docente | Campañas, material educativo y reportes; elimina registros |
| Estudiante | Registra actividades, participantes, inscripciones y recolecciones |
| Público (sin sesión) | Página de inicio con indicadores y material educativo |

Usuarios de demostración:

| Rol | Correo | Contraseña |
|---|---|---|
| Administrador | admin@uandina.edu.pe | Admin123* |
| Docente | docente@uandina.edu.pe | Docente123* |
| Estudiante | estudiante@uandina.edu.pe | Estudiante123* |

## Cómo ejecutar

### Opción A: todo en Docker (para la presentación)

```powershell
cd EcoRAEE_UAC
docker compose up -d --build
```

| Servicio | URL |
|---|---|
| Aplicativo web | http://localhost:8091 |
| API + Swagger | http://localhost:8090/swagger |
| MySQL | localhost:3308 (root / EcoRaee2026) |

La API crea las tablas y carga los datos de demostración al iniciar.

### Opción B: desarrollo con Visual Studio 2022

1. Levantar solo la base de datos: `docker compose up -d db`
2. Abrir `EcoRAEE_UAC.sln` y elegir el perfil de inicio **"API + Web"** en la barra de herramientas.
3. Presionar F5. La API se abre en `https://localhost:7277/swagger` y la Web en `https://localhost:7167`.

### Comandos útiles

```powershell
docker compose down        # detener
docker compose down -v     # detener y borrar la base de datos
docker compose logs -f api # ver registros de la API
```

## Base de datos

- `BaseDatos/01_esquema_bd_ecoraee.sql`: modelo físico, generado desde las migraciones de EF Core.
- `BaseDatos/02_bd_ecoraee_completa_con_datos.sql`: respaldo completo (estructura y datos de demostración).

Tablas: `usuarios`, `campanas`, `actividades_sensibilizacion`, `participantes`, `campana_participantes`, `materiales_educativos`, `recolecciones`.
