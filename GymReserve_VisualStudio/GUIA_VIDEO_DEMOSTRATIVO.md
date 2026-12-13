# Guion de demostración · 7 minutos

Antes de grabar, abra la solución, SSMS y Papercut. Use cuentas de demostración y una fecha futura sin citas. Oculte cualquier configuración privada.

| Tiempo | Acción y narración sugerida |
| --- | --- |
| 0:00–0:35 | Muestre el acceso. «GymReserve organiza las citas de un gimnasio. Cada servicio tiene capacidad para una persona por horario. Veremos cómo dos roles usan la misma agenda sin duplicar citas». |
| 0:35–1:15 | Expanda los cuatro proyectos. «Las entidades representan los datos. La interfaz llama a negocio para validar permisos. Los repositorios ejecutan procedimientos almacenados con conexiones breves. El único Singleton mantiene la sesión». Abra ReservaBL y ReservaRepository. |
| 1:15–2:00 | En SSMS muestre las claves de Reservas y el índice de agenda. Abra sp_RegistrarReserva, sp_ModificarReserva y el procedimiento compartido. «La transacción bloquea el servicio. Comparamos los dos extremos del intervalo y omitimos la propia cita al editarla. Cada reserva conserva el precio y los minutos contratados». |
| 2:00–2:55 | Entre como administrador. Señale las tarjetas. Busque Cliente Demo en Usuarios. Cree una cuenta de prueba, desactívela y vuelva a activarla. En Servicios cree una sesión de movilidad de 30 minutos por RD$ 350 y edite la descripción. Muestre cómo se desactiva y se reactiva. |
| 2:55–3:45 | Cierre sesión e ingrese como cliente. «Aquí consulto solo mi actividad. Usuarios y Reportes quedan reservados a administración». Elija Spinning para mañana a las 10:00. Muestre RD$ 500, 45 minutos y fin a las 10:45. Verifique disponibilidad y confirme. Abra el correo en Papercut. |
| 3:45–4:30 | Pulse Nueva y pruebe el mismo servicio a las 10:15. Lea el mensaje de ocupación. Pruebe a las 10:45. «Una cita puede empezar justo al terminar la anterior». Confirme esa segunda cita. |
| 4:30–5:20 | Seleccione la primera cita. Pulse Reprogramar, cámbiela a las 09:45 y guarde. Abra el segundo tipo de notificación. Luego cancele esa cita y acepte la confirmación. Muestre el estado Cancelada y el correo correspondiente. Verifique de nuevo las 09:45. |
| 5:20–6:00 | Regrese como administrador. Seleccione un cliente y reserve Yoga en otra hora. Muestre la acción Completar sobre una cita de demostración. «El administrador puede gestionar la agenda global y dar por terminada una sesión». |
| 6:00–6:45 | Abra Reportes. Marque ambas fechas y elija el día de prueba. Filtre por usuario, servicio y estado. Pulse Consultar, limpie filtros y señale ambos gráficos. «Los ingresos estimados excluyen cancelaciones. El porcentaje usa el total filtrado». Exporte el CSV y muestre sus columnas. |
| 6:45–7:00 | Cierre con el panel y PRUEBAS.md. «Al lanzar dos solicitudes simultáneas para el mismo servicio y hora, solo una se confirmó. Las reservas canceladas permanecen en el historial». |
