# Agencia de viajes - UltraGroup 

Este repositorio contiene la solución a la **Prueba Técnica para Back End Developer** de **UltraGroup**. para una plataforma moderna de alojamiento, escalable y mantenible para la gestión de catálogos de hoteles, habitaciones y reservas de una agencia de viajes.

## Stack Tecnologico

- **Lenguaje y Framework:** C# con **.NET 10**.

- **Base de Datos:** SQL Server.

- **Contenedor:** Docker.

- **Testing:** XUnit.

- **Autenticacion:** JWT.

- **Documentación de API:** OpenAPI / Scalar.

## Justificacion 

Se eligió un motor relacional debido a la naturaleza transaccional del dominio (evitar sobreventas de habitaciones mediante el uso de transacciones ACID) y la fuerte relación entre las entidades de negocio.

## Trade-offs

Sacrificamos la flexibilidad de esquema de una NoSQL en favor de la consistencia e integridad de los datos. En un escenario de alta concurrencia de lecturas globales, se podría migrar el catálogo de búsqueda a un motor de búsqueda como Elasticsearch o implementar Redis como capa de caché.

## Arquitectura de la Solucion

Para garantizar el desacoplamiento, la mantenibilidad y la testeabilidad del sistema, se ha estructurado el proyecto bajo los principios de **Clean Architecture**:

1.  **Domain:** Contiene las entidades (Ciudad, CodigoEmpleados, ComisionReserva, CorrelativoReserva, DetalleReserva, Empleado, EmpleadoRole, Genero, Habitacion, Hotel, Invitado, MensajeBandejaSalida, Reserva, Role, TipoDocumento, TipoHabitacion ) con sus reglas de negocio respectivas, value objects, eventos de dominio, enumeraciones, clases utilitarias, 
    Objetos de Transferencia de Datos (Dtos) y repositorios.

2.  **Application:** Contiene los casos de uso (Commands/Queries con patrón CQRS a través de MediatR), validadores, interfaces externas, servicios de aplicacion, comportamientos.

3.  **Infrastructure:** Contiene el acceso y persistencia de los datos (Entity Framework Core), implementacion de repositorios, integraciones externas (envío de emails, encriptacion, validacion de contraseñas y generacion de tokens), interceptores y tareas en segundo plano
    para procesar y convertir eventos de dominio en mensajes de bandeja de salida,
    
4.  **API:** Capa de presentación que expone los endpoints API con sus servicios (DI), provee un manejador de excepciones global junto con una bibliotecta de registro estructurado, encargada de controlar la autenticacion y el rate limiting.

## Requisitos previos

* .NET 10 SDK (https://dotnet.microsoft.com/download).

* WSL (https://learn.microsoft.com/es-es/windows/wsl/install)

* Docker Desktop (https://docs.docker.com/get-started/get-docker/)

## Instrucciones de Ejecución Local

**1.** Clonar el repositorio: git clone https://github.com/pipex98/agencia-viajes

**2.** Configurar las variables de entorno

**3** Configurar los secretos de usuarios

**4.** Ejecutar Docker Compose

**5.** Conectarse al contenedor agenciaviajes.database con las opciones:

* **Server name:** localhost,1433.
* **Authentication:** SQL Server Authentication.
* **Login:** ${DB_USER}.
* **Password:** ${DB_PASSWORD}.

**6.** Ejecutar el script agencia-viajes.sql

<pre>
La API con la interfaz de Scalar estará disponible en https://localhost:7236/scalar/v1 

.NET Aspire Dashboard estará disponible en http://localhost:18888/structuredlogs
</pre>

                        
##  Retos Técnicos Abordados y Soluciones

 ### Seguridad en el Backend

1. **Autenticación & Autorización:** Implementación de JWT (JSON Web Tokens) para proteger el endpoint de reservar habitacion (exclusivo para viajeros).  

2. **Proteccion contra inyeccion:** Uso de entity framework para proteger las consultas de una inyeccion SQL

3. **Rate Limiting:** Configuración de middleware nativo de .NET para mitigar ataques de denegación de servicio (DoS) en todos los endpoints.  

4. **Validación de Inputs:** Uso de FluentValidation en la capa de aplicación para sanitizar y verificar la estructura de las solicitudes antes de procesarlas.

5. **Secretos de usuario:** Uso seguro de secretos para la generacion de tokens y el envio de correos. 

6. **Https enforcement:** Configuracion de middlewares nativo de .net para interceptar todas las solicitudes entrantes que llegan a través del puerto no seguro (HTTP, normalmente el puerto 80) y las redirige automáticamente al puerto seguro (HTTPS, normalmente el puerto 443) con un código de estado HTTP 307 y añadir un encabezado de seguridad a las respuestas HTTPS.

7. **logging de eventos de seguridad:** para manejar una trazabilidad de lo que va sucediento dentro del sistema.

## Test Driven Development 

Uso del patron red-green-refactor para tener menos errores en el codigo, mas facil de mantener con un alcance controlado.
    
## Domain Driven Design

1. **Eventos de dominio:** Se implemento un evento de dominio llamado `ReservaCreadaDomainEvent` para notificar al invitado y asesor de viaje sobre cambios significativos en el estado de las entidades, como la creación de una reserva. Esto permite una arquitectura más reactiva y desacoplada, facilitando la integración con sistemas externos.

2. **Aggregates y AggregatesRoots:** Se definieron varios agregados de la siguiente manera para encapsular las reglas de negocio y asegurar que siempre se cumplan dentro del dominio:

    - **AggregatesRoots:** Hotel, Habitacion, Reserva, Invitado, Empleado, MensajeBandejaSalida, TipoHabitacion.
    
    - **Aggregates:** ComisionReserva, ContadorCorrelativoReserva, CodigoEmpleados, DetalleReserva.

3. **Value Objects:** Se implementaron algunos objetos de valor para encapsular conceptos del dominio que no tienen identidad propia, como `Dinero`, `Email`, `Periodo`, `Prefijo`.

## Telemetría y Observabilidad

El sistema está instrumentado utilizando **OpenTelemetry** integrando **.NET Aspire Dashboard** permitiendo monitoreo en tiempo real, rastreo distribuido y diagnóstico de rendimiento.

### 1. Capacidades Instrumentadas

* **Logs Estructurados:** Centralización de logs enriquecidos con `TraceId` para trazabilidad end-to-end de errores e incidentes.

* **Trazas Distribuidas (Traces):** Rastrear el recorrido completo de la peticion http.

* **Métricas (Metrics):** Supervisar el rendimiento, el estado y el comportamiento en tiempo real mediante mediciones numéricas recopiladas a lo largo del tiempo.

### ¿Como detectar cuellos de botella en produccion?

Cuando se reporte lentitud o degradación en el sistema, se debe seguir este flujo de diagnóstico dentro del **.NET Aspire Dashboard**: 

### Paso 1: Confirmar el Impacto (Metrics)

1. Ir a la sección **Metrics** y seleccionar el servicio afectado.

2. Analizar el gráfico http.server.request.duration.

3. **Foco:** Verificar si los percentiles **P95 o P99** superan el umbral de tolerancia (ej. > 1.5s).

4. Revisar las métricas del **Thread Pool**: un incremento súbito de hilos activos con baja CPU suele indicar bloqueos síncronos (*Thread Starvation*).

### Paso 2: Rastrear la Ruta Lenta (Traces)

1. Entrar a la sección **Traces** y ordenar la tabla por **Duration** (de mayor a menor).

2. Hacer clic en la petición con mayor latencia para abrir el diagrama de cascada (*Waterfall*).

3. **Foco:** Identificar la barra horizontal más larga para aislar la causa raíz: 

   - **Base de Datos:** Spans de tipo db.system prolongados o repetitivos (indican consultas N+1 o falta de índices).

   - **APIs Externas:** Spans de http.client que consumen el grueso del tiempo total de la transacción.
   
### Paso 3: Correlacionar y Extraer Evidencia (Logs)

1. Hacer clic en el span lento y copiar el **Trace ID**.

2. ir a **Structured Logs** y filtrar por ese Trace ID.

3. Revisar la secuencia exacta de logs y excepciones (TaskCanceledException, timeouts, etc.) asociados cronológicamente a ese fallo.

## Clean Code

La solucion aplica cuatro de los principios SOLID para garantizar un código limpio, modular y escalable que facilita el mantenimiento y su evolución a largo plazo:

### 1. Responsabilidad Única (Single Responsibility Principle)

Cada entidad tiene una sola razón para existir. Con una tarea clara y bien definida.

### 2. Abierto/Cerrado (Open/Closed Principle)

los comportamientos de MediatR (ValidationBehavior y RequestResponseLoggingBehavior) se agregan como piezas extensibles, sin tener que modificar cada handler.

### 4. Segregación de Interfaces (Interface Segregation Principle)

Las interfaces son específicas; por ejemplo, IHotelRepository expone operaciones de hoteles y IEmailService, el envío de correos.

### 5. Inversión de Dependencias (Dependency Inversion Principle)

Los servicios como IHotelRepository e IEmailService se registran mediante interfaces, asociadas a implementaciones en Infrastructure.

## Patrones de diseño

### 1. Repository

Centraliza las interacciones con la base de datos y poder cambiar el motor sin afectar el resto de las capas.

### 2. Unit of Work

Garantiza que todas las operaciones de escritura en la base de datos se realicen dentro de una transacción atómica, asegurando la consistencia de los datos.

### 3. Mediator

Centraliza la comunicacion compleja entre multiples objetos a través de un único objeto mediator. 

### 4. Pipeline / Chain of Responsibility

Intercepta las solicitudes de MediatR para validar y registrar datos.

### 5. Outbox

Guarda los eventos de dominio en una bandeja de salida para despues procesarlos.

### 6. Dependency Injection

Desacopla las dependencias y facilitar la prueba unitaria de los componentes.

### 6. CQRS

Separa las operaciones de escritura (Commands) de las operaciones de lectura (Queries).


## Uso de IA en el Desarrollo

**Herramientas utilizadas**: GitHub Copilot.

**Casos de uso**: para autocompletar codigo, finalizar features, traducir consultas SQL a LINQ con entity framework y escribir
test unitarios y de integracion.  

Todo código generado por IA fue revisado y probado manualmente línea por línea.  

## Pruebas

En el proyecto AgenciaViajes.API.Tests se incluye dos pruebas unitarias para un flujo crítico de negocio **(Crear Reserva y Calcular Precio)**.  

## Colección de Postman

En la raíz del proyecto estara el archivo AgenciaViajes-API.postman_collection.json con todas las peticiones listas para importar en Postman, organizadas por:  

**Auth** - **Empleados** - **Habitaciones** - **Hoteles** - **Invitados** - **Reservas** - **Tipos Habitaciones**

## Orquestación

**Flujo del Agente:** Crear hotel, Modificar hotel, Crear tipo habitacion, Asignar habitación, Modificar tipo habitacion, Obtener reservas por invitado, Habilitar hotel, Desabilitar hotel, Habilitar Habitacion, Desabilitar Habitacion,  

**Flujo del Viajero:** Registrarse, Autenticarse, Buscar habitaciones disponibles, Crear reserva.  
