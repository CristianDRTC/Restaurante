# Restaurante — Sistema de reservas y administración

Aplicación web hecha con **ASP.NET Core MVC (C#)**, **SQL Server**, **Entity Framework Core** y **Tailwind CSS**.

Permite:

- Iniciar sesión y registrar cuentas con rol **Usuario** o **Admin**.
- Crear cuentas de administrador con un **código de verificación**.
- Ver una página de inicio con presentación, carta, galería y reservas.
- Reservar mesas y guardar el estado en SQL Server.
- Administrar mesas, usuarios y clientes desde el panel de administrador.
- Consultar un **manual de usuario** integrado desde el botón flotante.
- Ejecutar la lógica de base de datos con **procedimientos almacenados**.

---

## 1. Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download) o superior.
- **SQL Server** encendido y accesible por red.
  - Puede ser SQL Server local, SQL Server en Docker o una instancia remota.
- Un navegador web.

Para comprobar que tienes .NET instalado:

```bash
dotnet --version
```

---

## 2. Configurar SQL Server

La cadena de conexión está en `appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "RestauranteDB": "Server=localhost,1433;Database=RestauranteDB;User Id=sa;Password=ReplaceWithYourSqlServerPassword;TrustServerCertificate=True;Encrypt=True"
  }
}
```

Cambia `Password=ReplaceWithYourSqlServerPassword` por la contraseña real de tu usuario `sa` (o por el usuario que uses).

Ejemplo:

```json
"RestauranteDB": "Server=localhost,1433;Database=RestauranteDB;User Id=sa;Password=MiClaveSegura123;TrustServerCertificate=True;Encrypt=True"
```

> **Importante:** no subas tu contraseña real a un repositorio público. Para un proyecto real, usa `dotnet user-secrets` o variables de entorno.

### Opción con Docker (Linux/macOS)

Si no tienes SQL Server instalado, puedes levantarlo con Docker:

```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=MiClaveSegura123" \
  -p 1433:1433 --name sqlserver-restaurante -d \
  mcr.microsoft.com/mssql/server:2022-latest
```

Luego usa esa misma contraseña en `appsettings.Development.json`.

---

## 3. Ejecutar la aplicación

Instala las dependencias web una sola vez:

```bash
npm install
dotnet restore
```

En desarrollo, abre dos terminales desde la carpeta del proyecto.

Terminal 1, para compilar Tailwind y actualizar las vistas al guardar cambios:

```bash
npm run dev
```

Espera a que aparezca `Done` y deja esa terminal abierta. En la terminal 2, inicia la aplicación:

```bash
dotnet run
```

El proyecto abre en:

```text
http://localhost:5034
```

Al terminar, detén ambos procesos con `Ctrl+C` en sus respectivas terminales.

Al iniciar, la aplicación hace automáticamente esto:

1. Crea la base de datos `RestauranteDB` si no existe.
2. Crea las tablas si no existen.
3. Crea o actualiza los **procedimientos almacenados**.
4. Inserta mesas, platos y un usuario administrador inicial si la base está vacía.

Si SQL Server no está disponible, la consola muestra un mensaje claro con el error y detiene el arranque.

---

## 4. Usuarios iniciales

### Administrador creado automáticamente

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `Admin2026` | Admin |

> Cámbiala después de tu primera entrada. Si prefieres no usar este usuario, puedes crear otro administrador desde **Registro** con el código de verificación.

### Código para crear nuevos administradores

El código por defecto es:

```text
Admin2026
```

Se puede cambiar en `appsettings.json`:

```json
{
  "Admin": {
    "ClaveRegistro": "TuCodigoNuevo"
  }
}
```

Los administradores deben cumplir estos requisitos de contraseña:

- Mínimo 8 caracteres.
- Al menos una letra mayúscula.
- Al menos un número.

El código se valida en el servidor. No se muestra en la página ni en el manual público.

---

## 5. Cómo se usa la página

### Inicio de sesión y registro

1. Entra a `http://localhost:5034`.
2. Escribe tu usuario y contraseña.
3. Si no tienes cuenta, pulsa **Regístrate aquí**.
4. Elige el rol:
   - **Usuario:** puede ver el inicio, la carta y reservar mesas.
   - **Administrador:** además puede entrar al panel, gestionar mesas, usuarios y clientes. Requiere el código de administrador.
5. Al crear la cuenta, vuelve al Login e ingresa.

### Página de Inicio

La página principal incluye:

- **Hero:** presentación del restaurante, horario y accesos rápidos.
- **Historia:** “Del fuego directo a tu mesa”.
- **La carta:** plato destacado y menú por categorías con precios en pesos colombianos.
- **Galería:** ambiente, platos y bebidas.
- **Reserva tu mesa:** pasos, estados y mesas disponibles en tiempo real.
- **Footer:** horarios y accesos.

Para reservar:

1. Baja hasta **Reserva tu mesa**.
2. Elige una mesa en estado **Disponible** (verde).
3. Pulsa **Reservar esta mesa**.
4. La mesa cambia a **Reservada** y aparece un mensaje de confirmación.

### Panel de administrador

Solo para cuentas con rol **Admin**:

- Ver cuántas mesas están disponibles, reservadas y ocupadas.
- Ver el total de clientes registrados.
- Agregar mesas indicando número y capacidad.
- Cambiar el estado de una mesa: **Disponible**, **Reservada** u **Ocupada**.
- Cambiar el rol de un usuario entre **Admin** y **Usuario**.
- Activar o desactivar usuarios.
- No puedes desactivar tu propia cuenta ni cambiar tu propio rol mientras estás conectado.

### Clientes

Desde **Clientes** en la barra superior (solo Admin):

- Buscar por documento, nombre o apellido.
- Crear un cliente nuevo.
- Editar sus datos.
- Activar o desactivar un cliente sin borrar su historial.
- El documento es único: no se permiten duplicados.

### Manual de usuario

En todas las páginas hay un botón flotante en la esquina inferior derecha con el **Manual de usuario**. Incluye:

1. Primeros pasos y verificación de administrador.
2. Inicio y reservas.
3. Panel de administrador.
4. Clientes.
5. Seguridad y sesión.
6. Preguntas frecuentes.

También se puede abrir desde el pie de página del Inicio.

---

## 6. Procedimientos almacenados

Cada procedimiento está en su propio archivo dentro de `Database/Procedimientos/`. El comentario al inicio de cada archivo explica para qué sirve. Al iniciar, la aplicación ejecuta esos archivos automáticamente. La tabla de reservas se prepara desde `Database/Schema/Reservas.sql`.

| Área | Procedimientos |
|---|---|
| Mesas | `sp_Mesas_Listar`, `sp_Mesas_Crear`, `sp_Mesas_CambiarEstado` |
| Usuarios | `sp_Usuarios_Listar`, `sp_Usuarios_ObtenerPorNombre`, `sp_Usuarios_Existe`, `sp_Usuarios_Crear`, `sp_Usuarios_CambiarEstado`, `sp_Usuarios_CambiarRol` |
| Clientes | `sp_Clientes_Listar`, `sp_Clientes_Obtener`, `sp_Clientes_ExisteDocumento`, `sp_Clientes_Crear`, `sp_Clientes_Actualizar`, `sp_Clientes_CambiarEstado`, `sp_Clientes_Contar` |
| Carta | `sp_Categorias_Listar`, `sp_Productos_Listar` |
| Reservas | `sp_Reservas_Crear` |

Desde C# se usan así:

```csharp
var mesas = await _context.Mesas
    .FromSqlRaw("EXEC dbo.sp_Mesas_Listar")
    .ToListAsync();

var resultado = await _context.ResultadosOperacion
  .FromSqlRaw(
    "EXEC dbo.sp_Reservas_Crear @IdMesa = {0}, @Nombre = {1}, @Telefono = {2}, @Correo = {3}, @Fecha = {4}, @Hora = {5}, @Personas = {6}, @Nota = {7}",
    reserva.IdMesa, reserva.Nombre, reserva.Telefono, reserva.Correo,
    reserva.Fecha, reserva.Hora, reserva.Personas, reserva.Nota)
    .ToListAsync();
```

La reserva solicita nombre, teléfono, mesa, día, hora y cantidad de personas. El correo y la nota son opcionales. El procedimiento valida capacidad y evita reservar la misma mesa en horarios que se crucen; cada reserva ocupa dos horas. Los procedimientos de operación devuelven `Exito` y `Mensaje` para mostrar el resultado.

---

## 7. Estructura del proyecto

```text
Restaurante/
├── Controllers/          Controladores MVC (Cuenta, Home, Admin, Clientes)
├── Data/                 DbContext, datos iniciales y preparación de la base de datos
├── Database/             Scripts SQL y procedimientos almacenados
├── Models/               Entidades y ViewModels
├── Services/             Servicio de clientes
├── Views/                Vistas Razor
│   ├── Admin/            Panel de administrador
│   ├── Clientes/         CRUD de clientes
│   ├── Cuenta/           Login y registro
│   ├── Home/             Página de inicio
│   └── Shared/           Layout, footer, manual y fondo animado
├── wwwroot/
│   ├── css/              Estilos globales
│   ├── images/           Fotografías del restaurante
│   └── js/               JavaScript del sitio
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── Restaurante.csproj
```

---

## 8. Solución de problemas

### “Login failed for user 'sa'”

- La contraseña de `appsettings.Development.json` no coincide con la de SQL Server.
- SQL Server puede tener deshabilitado el inicio de sesión con usuario `sa`.
- Revisa mayúsculas, minúsculas y caracteres especiales.

### “A network-related or instance-specific error…”

- SQL Server no está encendido.
- El puerto no es `1433` o el contenedor no está corriendo.
- Prueba:

```bash
docker ps
```

### La aplicación no abre

- Revisa la consola: allí aparece el error de conexión.
- Verifica que el puerto `5034` esté libre.
- Si cambiaste el puerto, usa la URL que muestra `dotnet run`.

### Quiero reiniciar los datos de ejemplo

Elimina la base de datos y vuelve a ejecutar:

```sql
DROP DATABASE RestauranteDB;
```

Luego:

```bash
dotnet run
```

La aplicación la crea de nuevo con mesas, carta y administrador inicial.

---

## 9. Notas de diseño y créditos

- Tipografías: **Playfair Display** y **Plus Jakarta Sans** (Google Fonts).
- Interfaz: **Tailwind CSS**.
- Fotografías de ejemplo: [Unsplash](https://unsplash.com/license). Están guardadas localmente en `wwwroot/images` para que la página no dependa de internet. Puedes reemplazarlas por fotos propias conservando los nombres de archivo.
- El fondo animado de brasas está hecho con Canvas y respeta `prefers-reduced-motion`.

---

## 10. Recomendaciones para producción

Este proyecto está pensado como base académica y funcional. Antes de usarlo en producción:

- Cambia la contraseña del administrador inicial.
- Cambia el código de administrador por uno privado y robusto.
- Usa `dotnet user-secrets` o variables de entorno para las credenciales.
- Activa HTTPS y un certificado válido.
- Agrega recuperación de contraseña y auditoría de acciones.
- Haz copias de seguridad de la base de datos.

¡Listo! Con `dotnet run` deberías poder entrar, reservar y administrar el restaurante.
