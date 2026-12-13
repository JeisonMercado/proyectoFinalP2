# GymReserve

Aplicación universitaria de escritorio para gestionar reservas de gimnasio en pesos dominicanos (RD$). Requiere Windows, Visual Studio 2022 con desarrollo de escritorio .NET, Developer Pack de .NET Framework 4.8 y SQL Server 2016 SP1 o posterior. No necesita bibliotecas comerciales ni paquetes externos para funcionar.

[Instalación](GUIA_INSTALACION.md) · [Pruebas](PRUEBAS.md) · [Guion de demostración](GUIA_VIDEO_DEMOSTRATIVO.md)

## Organización

| Proyecto | Responsabilidad |
| --- | --- |
| GymReserve.Entities | Modelos de usuario, servicio y reserva. Sesion.Actual es el único Singleton y se limpia al cerrar sesión. |
| GymReserve.DAL | Repository con tres interfaces e implementaciones. ADO.NET ejecuta procedimientos con parámetros tipados y libera la conexión después de cada operación. |
| GymReserve.BL | Autenticación PBKDF2-HMAC-SHA256 con sal aleatoria de 16 bytes, 600 000 iteraciones y clave derivada de 32 bytes. Comprueba cuenta activa, rol y propiedad. Coordina informes, CSV y SMTP. |
| GymReserve.UI | Siete formularios WinForms con diseñador. Vista comparte estilos, tablas y paginación. Los gráficos, tarjetas y tablas se generan al abrir cada pantalla. |

La UI referencia BL y Entities. BL referencia DAL y Entities. DAL solo depende del proyecto Entities y del framework.

## Uso

- El registro público crea clientes. Un administrador puede modificar roles, restablecer contraseñas y dar de baja cuentas o servicios mediante desactivación. Al editar una cuenta, deje la contraseña vacía para conservarla.
- El cliente consulta el catálogo activo, reserva para sí mismo y administra su historial. El administrador elige cliente y puede marcar sesiones como completadas.
- Para cambiar una cita, seleccione la fila, pulse Reprogramar, ajuste fecha y hora y pulse Guardar. El cliente y el servicio se conservan. Para cambiar de servicio, cancele y cree otra reserva.
- Cada servicio admite una reserva confirmada simultánea. El procedimiento compartido sp_VerificarDisponibilidad bloquea la fila del servicio con UPDLOCK y HOLDLOCK durante la transacción. Vuelve a comprobar el intervalo al guardar. Existe conflicto si el inicio guardado es anterior al fin propuesto y el fin guardado es posterior al inicio propuesto. Se excluye la reserva en edición. Una comprobación sin guardar no retiene el horario.
- Se conservan precio y duración originales. El fin es una columna calculada. Las cancelaciones siguen visibles y liberan el horario. Los ingresos estimados suman confirmadas y completadas. El porcentaje de cancelación usa todas las filas filtradas. Las fechas incluyen ambos días y se aplican al inicio.
- Los informes y el CSV incluyen todas las páginas del resultado consultado. El archivo usa UTF-8 y punto y coma. Las tablas paginan en memoria en bloques de diez filas.

## Alcance

Las fechas se interpretan en hora local. Use la misma zona horaria en servidor y clientes. Se admite una duración de 1 a 1440 minutos. La aplicación está pensada para un laboratorio de confianza con autenticación integrada de Windows. Los permisos de negocio se aplican en el cliente de escritorio. Quien tenga acceso directo a SQL podría invocar procedimientos fuera de la aplicación. Para uso en equipos no confiables, traslade la autorización a un servicio controlado y restrinja las cuentas SQL. Cambie las claves de demostración y evite distribuir configuraciones privadas.
