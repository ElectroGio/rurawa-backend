# Migración a Microsoft Identity con JWT

## 📋 Resumen de Cambios

Se ha migrado completamente el sistema de autenticación de AWS Cognito a Microsoft Identity con JWT. El sistema ahora incluye:

- ✅ Microsoft Identity para gestión de usuarios
- ✅ JWT (JSON Web Tokens) para autenticación
- ✅ Refresh tokens para mantener sesiones
- ✅ Validación de teléfono con SMS (Twilio)
- ✅ Sistema de roles y permisos basado en políticas
- ✅ Arquitectura limpia con CQRS
- ✅ Integración completa frontend-backend
- ✅ Pruebas unitarias

## 🔧 Configuración del Backend

### 1. Actualizar appsettings.json

```json
{
  "JwtSettings": {
    "Secret": "CAMBIAR-ESTE-SECRET-POR-UNO-SEGURO-DE-AL-MENOS-32-CARACTERES",
    "Issuer": "RurawaAPI",
    "Audience": "RurawaClient",
    "ExpirationInMinutes": 60,
    "RefreshTokenExpirationInDays": 7
  },
  "SmsSettings": {
    "AccountSid": "TU_TWILIO_ACCOUNT_SID",
    "AuthToken": "TU_TWILIO_AUTH_TOKEN",
    "PhoneNumber": "TU_TWILIO_PHONE_NUMBER"
  }
}
```

### 2. Instalar Dependencias

```bash
cd rurawa-backend
dotnet restore
```

### 3. Crear Migración de Identity

```bash
cd Infrastructure
dotnet ef migrations add AddIdentityTables --startup-project ../WebApi
dotnet ef database update --startup-project ../WebApi
```

### 4. Crear Roles por Defecto

Ejecuta este script SQL en tu base de datos:

```sql
-- Insertar roles de Identity
INSERT INTO "AspNetRoles" ("Id", "Name", "NormalizedName", "ConcurrencyStamp")
VALUES 
    (gen_random_uuid(), 'Admin', 'ADMIN', gen_random_uuid()::text),
    (gen_random_uuid(), 'User', 'USER', gen_random_uuid()::text),
    (gen_random_uuid(), 'Manager', 'MANAGER', gen_random_uuid()::text);
```

## 🚀 Endpoints de la API

### Autenticación

#### Registro
```http
POST /api/authentication/register
Content-Type: application/json

{
  "email": "usuario@example.com",
  "password": "Password123!",
  "firstName": "Juan",
  "lastName": "Pérez",
  "documentNumber": "12345678",
  "countryCode": "+57",
  "phoneNumber": "3001234567",
  "companyId": "guid-de-la-compania"
}
```

**Respuesta:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "base64-encoded-token",
  "userId": "guid",
  "email": "usuario@example.com",
  "roles": ["User"],
  "isPhoneVerified": false
}
```

#### Login
```http
POST /api/authentication/login
Content-Type: application/json

{
  "email": "usuario@example.com",
  "password": "Password123!"
}
```

#### Verificar Teléfono
```http
POST /api/authentication/verify-phone
Content-Type: application/json

{
  "userId": "guid-del-usuario",
  "code": "123456"
}
```

#### Reenviar Código de Verificación
```http
POST /api/authentication/resend-verification-code/{userId}
```

#### Olvidé mi Contraseña
```http
POST /api/authentication/forgot-password
Content-Type: application/json

{
  "email": "usuario@example.com"
}
```

#### Restablecer Contraseña
```http
POST /api/authentication/reset-password
Content-Type: application/json

{
  "email": "usuario@example.com",
  "token": "reset-token-from-email",
  "newPassword": "NewPassword123!"
}
```

#### Refrescar Token
```http
POST /api/authentication/refresh-token
Content-Type: application/json

{
  "refreshToken": "refresh-token-here"
}
```

#### Obtener Usuario Actual
```http
GET /api/authentication/me
Authorization: Bearer {access-token}
```

## 🎨 Configuración del Frontend

### 1. Variables de Entorno

Crea o actualiza `.env` en `rurawa-client`:

```env
VITE_API_BASE_URL=https://rurawa-backend.onrender.com/api
```

### 2. Instalar Dependencias

```bash
cd rurawa-client
npm install
```

### 3. Uso de Autenticación

El frontend ya está configurado con:
- Interceptor automático de JWT
- Refresh token automático cuando el access token expira
- Redirección automática al login si el refresh token falla

## 🔐 Sistema de Roles y Permisos

### Usar Permisos en Controladores

```csharp
using WebApi.Authorization;

[HasPermission("CanAccessAdminPanel")]
[HttpGet("admin")]
public IActionResult AdminOnly()
{
    return Ok("Solo administradores pueden ver esto");
}

[HasPermission("CanManageUsers")]
[HttpPost("users")]
public IActionResult ManageUsers()
{
    return Ok("Solo usuarios con permiso pueden gestionar usuarios");
}
```

### Permisos Disponibles

Los permisos se definen en `Domain/Entities/JsonModels/Permissions.cs`:
- `CanAccessAdminPanel`: Acceso al panel de administración
- `CanManageUsers`: Gestión de usuarios

### Agregar Nuevos Permisos

1. Actualiza `Permissions.cs`:
```csharp
public class Permissions
{
    public bool CanAccessAdminPanel { get; private set; }
    public bool CanManageUsers { get; private set; }
    public bool CanManageProjects { get; private set; } // Nuevo permiso
}
```

2. Actualiza `PermissionHandler.cs`:
```csharp
private bool HasPermission(Permissions permissions, string requiredPermission)
{
    return requiredPermission switch
    {
        "CanAccessAdminPanel" => permissions.CanAccessAdminPanel,
        "CanManageUsers" => permissions.CanManageUsers,
        "CanManageProjects" => permissions.CanManageProjects, // Nuevo
        _ => false
    };
}
```

3. Registra la política en `Startup.cs`:
```csharp
options.AddPolicy("Permission:CanManageProjects", policy =>
    policy.Requirements.Add(new PermissionRequirement("CanManageProjects")));
```

## 🧪 Ejecutar Pruebas

```bash
cd rurawa-backend/Tests
dotnet test
```

## 📝 Estructura del Proyecto

```
rurawa-backend/
├── Application/
│   ├── Authentication/
│   │   ├── Commands/
│   │   │   ├── Login/
│   │   │   ├── Register/
│   │   │   ├── VerifyPhone/
│   │   │   ├── ResetPassword/
│   │   │   ├── RefreshToken/
│   │   │   └── ResendVerificationCode/
│   │   └── DTOs/
│   ├── Abstractions/
│   │   └── Services/
│   │       ├── IJwtService.cs
│   │       └── ISmsVerificationService.cs
│   └── Settings/
│       ├── JwtSettings.cs
│       └── SmsSettings.cs
├── Infrastructure/
│   └── Identity/
│       ├── ApplicationUser.cs
│       ├── ApplicationRole.cs
│       ├── JwtService.cs
│       └── SmsVerificationService.cs
├── WebApi/
│   └── Authorization/
│       ├── PermissionRequirement.cs
│       ├── PermissionHandler.cs
│       └── HasPermissionAttribute.cs
└── Tests/
    └── Authentication/
        └── Commands/
```

## 🔄 Flujo de Autenticación

1. **Registro**: Usuario se registra → Se crea cuenta Identity → Se envía código SMS → Retorna tokens
2. **Login**: Usuario ingresa credenciales → Valida → Retorna tokens
3. **Verificación SMS**: Usuario ingresa código → Valida código → Marca teléfono como verificado
4. **Acceso a Recursos**: Cliente envía token → Backend valida → Verifica permisos → Retorna datos
5. **Token Expirado**: Token expira → Cliente usa refresh token → Obtiene nuevo access token
6. **Refresh Token Expirado**: Refresh token expira → Redirige a login

## ⚠️ Importantes Notas de Seguridad

1. **Cambiar el Secret de JWT** en producción a un valor seguro y único
2. **Configurar Twilio** con credenciales reales para SMS
3. **HTTPS obligatorio** en producción
4. **Variables de entorno** para secretos sensibles
5. **Rate limiting** en endpoints de autenticación
6. **Validación de emails** antes de enviar códigos de restablecimiento

## 🐛 Troubleshooting

### Error: "No se puede conectar a la base de datos"
- Verifica la cadena de conexión en `appsettings.json`
- Asegúrate de haber ejecutado las migraciones

### Error: "Invalid token"
- Verifica que el JWT Secret sea el mismo en todas las instancias
- Comprueba que el token no haya expirado

### Error: "SMS no se envía"
- Verifica las credenciales de Twilio
- Comprueba el formato del número de teléfono (+código país + número)

### Error: "Unauthorized" en endpoints protegidos
- Verifica que el token se esté enviando correctamente en el header
- Comprueba que el usuario tenga los permisos necesarios

## 📚 Recursos Adicionales

- [Microsoft Identity Documentation](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)
- [Twilio SMS API](https://www.twilio.com/docs/sms)

## 🤝 Contribuir

Para agregar nuevas funcionalidades:
1. Sigue el patrón CQRS
2. Agrega validación con FluentValidation
3. Implementa pruebas unitarias
4. Actualiza esta documentación
