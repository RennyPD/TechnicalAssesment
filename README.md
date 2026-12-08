# Technical Assessment API

API REST en ASP.NET Core y .NET 8. Permite registrar usuarios e iniciar sesión con un JWT para consultar y crear publicaciones de prueba mediante JSONPlaceholder.

## Ejecutar en local

Necesitas el SDK de .NET 8 y conexión a Internet para restaurar los paquetes y consultar JSONPlaceholder. Desde la raíz del repositorio ejecuta lo siguiente.

```powershell
dotnet restore TechnicalAssesment.sln
dotnet dev-certs https --trust
dotnet run --project TechnicalAssesment.Api --launch-profile https
```

Abre [Swagger UI](https://localhost:7045/swagger/index.html). El perfil `https` inicia la API en el entorno `Development`.

## Endpoints

| Método y ruta | Acceso | Resultado |
| --- | --- | --- |
| `POST /api/auth/register` | Público | `201` con el identificador, el nombre, el correo y el `accessToken`. Devuelve `400` si falla la validación o si el correo ya existe. |
| `POST /api/auth/login` | Público | `200` con el `accessToken`. Devuelve `401` si las credenciales son incorrectas. |
| `GET /api/posts` | JWT | `200` con la lista de publicaciones. |
| `POST /api/posts` | JWT | `201` con la publicación simulada. |

Las rutas de publicaciones devuelven `401` si falta el token o si el token es inválido.

## Probar el flujo en Swagger

1. Ejecuta `POST /api/auth/register` con los datos del ejemplo.

   ```json
   {
     "name": "Ana Pérez",
     "email": "ana@example.test",
     "password": "Prueba!2026"
   }
   ```

2. Para probar el inicio de sesión, envía el mismo `email` y `password` a `POST /api/auth/login`.
3. Copia el `accessToken` del registro o del login. En Swagger pulsa **Authorize** y pega solo el valor del token. En otros clientes HTTP usa `Authorization: Bearer <token>`.
4. Ejecuta `GET /api/posts`. Luego prueba `POST /api/posts` con el siguiente cuerpo.

   ```json
   {
     "userId": 1,
     "title": "Publicación de prueba",
     "body": "Ejemplo enviado desde Swagger"
   }
   ```

5. Quita la autorización en Swagger y repite el GET para comprobar el `401`.

## Cómo está organizada la API

- Los controladores reciben las peticiones y delegan en los servicios de autenticación y publicaciones mediante inyección de dependencias.
- FluentValidation valida las entradas. Las expresiones regulares y la longitud mínima de la contraseña se leen desde `appsettings.json`.
- BCrypt guarda el hash de la contraseña. EF Core InMemory mantiene los usuarios y los tokens asociados a cada usuario mientras se ejecuta la API.
- El cliente HTTP consulta JSONPlaceholder. Un manejador global convierte las excepciones en respuestas HTTP.

## Configuración y límites

- La clave JWT de `appsettings.json` es pública y sirve exclusivamente para desarrollo local. El token vence a los 30 minutos con la configuración predeterminada.
- Al reiniciar la aplicación se pierden los usuarios y sus tokens. Para volver a probar el flujo, registra el usuario otra vez.
- JSONPlaceholder simula la creación de publicaciones. El POST devuelve una respuesta de ejemplo y la publicación no se conserva en el servicio. [Guía de JSONPlaceholder](https://jsonplaceholder.typicode.com/guide/)

## Pruebas

```powershell
dotnet build TechnicalAssesment.sln
dotnet test TechnicalAssesment.sln
```

Las pruebas xUnit del validador de publicaciones cubren una solicitud válida, identificadores de usuario menores a 1 y campos de título o contenido vacíos.
