# 🚀 Arquitectura de Microservicios - Plataforma de Reportes

## 📌 Descripción General
Sistema modular basado en microservicios para gestión de reportes, autenticación, chat y evidencias.

---

## � Servicios y Responsabilidades

### 1. **Auth Service** 🔐
**Responsabilidad**:
- Manejar login/registro de usuarios
- Emitir/validar JWTs con roles/claims
- Gestionar refresh tokens
- Integrar SSO/OAuth2, validación de correo/SMS

**No hace**:
- Almacenar perfiles de usuario
- Lógica de negocio de otros dominios

---

### 2. **Servicio de Usuarios** 👥
**Responsabilidad**:
- Almacenar información de perfil (nombre, email, teléfono)
- Gestión de datos personales
- Asociación de roles (referencial)

**No hace**:
- Autenticación o validación de credenciales

---

### 3. **Servicio de Chat** 💬
**Responsabilidad**:
- Comunicación en tiempo real (WebSockets)
- Historial de conversaciones por caso
- Integración con notificaciones

**No hace**:
- Procesamiento de reclamos/contratos
- Autenticación (valida JWT via Gateway)

---

### 4. **Servicio de Reportes** 🚨
**Responsabilidad**:
- Registro de reportes de estafas
- Clasificación y seguimiento de estados
- Relación con evidencias/usuarios

**No hace**:
- Procesamiento directo de evidencias
- Notificaciones (emite eventos)

---

### 5. **Servicio de Contratos** 📝
**Responsabilidad**:
- Gestión de contratos de operaciones
- Metadatos (fechas, partes, estados)
- Integración con evidencias

**No hace**:
- Almacenamiento de archivos grandes

---

## 🗃️ Bases de Datos por Servicio

| Servicio         | Base de Datos       | Justificación                          |
|------------------|---------------------|----------------------------------------|
| Auth             | PostgreSQL          | Datos estructurados y ACID             |
| Usuarios         | PostgreSQL          | Relaciones complejas                   |
| Chat             | MongoDB + Redis     | Histórico flexible + cache mensajes    |
| Reportes         | PostgreSQL          | Consultas complejas                    |
| Contratos        | MongoDB             | Flexibilidad con documentos            |
| Evidencias       | MongoDB + S3        | Metadatos + archivos binarios          |
| Logs             | Elasticsearch       | Búsqueda y análisis avanzado           |
| Notificaciones   | PostgreSQL          | Seguimiento de estados                 |

---

## 🔗 Comunicación entre Servicios

### 🔄 Sincrónica (gRPC)
```mermaid
graph LR
  Gateway-->|Validar token|Auth
  Auth-->|Obtener perfil|Usuarios
  Usuarios-->|Subir archivos|Evidencias
  Reportes-->|Adjuntar pruebas|Evidencias
graph LR
  Reportes-->|Nuevo reporte|Notificaciones
  Chat-->|Nuevo mensaje|Notificaciones
  CualquierServicio-->|Logs|Auditoría
