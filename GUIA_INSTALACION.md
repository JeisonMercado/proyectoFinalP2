# Instalación en Windows

1. Extraiga el ZIP y abra Visual Studio Installer. En Visual Studio 2022 elija Modificar y active **Desarrollo de escritorio de .NET**. En Componentes individuales incluya SDK y paquete de destino de .NET Framework 4.8. Reinicie Visual Studio tras instalar.
2. Instale SQL Server Express o Developer y SQL Server Management Studio (SSMS). Compruebe que el servicio del motor esté iniciado. Conéctese mediante autenticación de Windows. Para instalar necesita permiso de creación de bases y objetos. Para ejecutar necesita acceso a GymReserve y permiso de ejecución de sus procedimientos.
3. En SSMS abra GymReserve.sql y ejecute el archivo completo con F5. Verifique que no haya errores en Mensajes. Actualice Bases de datos. Encontrará GymReserve con Usuarios, Servicios, Reservas y la marca de instalación. La primera instalación agrega dos cuentas y seis servicios. Ejecuciones posteriores actualizan procedimientos y vista, sin reiniciar claves ni borrar reservas. El script no migra esquemas ajenos anteriores.
4. Abra GymReserve.sln. En GymReserve.UI/App.config busque la conexión Gym. La cadena de entrega es `Data Source=.\SQLEXPRESS;Initial Catalog=GymReserve;Integrated Security=True;TrustServerCertificate=True`. Sustituya solo el valor de Data Source por el servidor que funcionó en SSMS. Para la instancia predeterminada de este equipo use `.` y para otra instancia nombrada use, por ejemplo, `EQUIPO\GIMNASIO`. En XML se escribe una sola barra invertida.
5. Establezca GymReserve.UI como proyecto de inicio. Elija Release o Debug y Any CPU. En Compilar elija Recompilar solución. Inicie con F5 o Ctrl+F5. El ejecutable y sus dependencias se generan juntos en GymReserve.UI/bin dentro de la configuración elegida. Una recompilación puede reemplazar el archivo .exe.config por App.config.
6. Inicie sesión y confirme que el panel muestra seis servicios activos al instalar desde cero. En Reservas seleccione una fecha futura. Si aparece un error SQL, verifique la instancia, el servicio, los permisos de Windows y que haya ejecutado todos los lotes del script.

| Rol | Correo | Contraseña inicial |
| --- | --- | --- |
| Administrador | admin@gym.local | Admin123! |
| Cliente | cliente@gym.local | Cliente123! |

Estas claves son públicas para demostración. La base almacena únicamente la sal y el resultado de PBKDF2.

## Correo opcional

Para la demostración abra Papercut SMTP en localhost, puerto 25, sin TLS ni autenticación. Si escucha en otro puerto, actualice Puerto. Los correos de prueba con dominio gym.local solo sirven en un receptor local. Confirme, reprograme o cancele una reserva y abra el mensaje capturado.

Para Gmail use Host smtp.gmail.com, Puerto 587, TLS true y la misma dirección de Gmail en Cuenta y Remitente. Use una contraseña de aplicación en la variable de entorno de usuario GYM_SMTP_CLAVE. Reinicie Visual Studio para que herede la variable. La clave de configuración Clave es una alternativa para un entorno privado. No comparta ese archivo si contiene secretos. Pruebe con una dirección real autorizada.

El envío comienza después de guardar. Si falla, la aplicación avisa y conserva los cambios. No reenvía automáticamente. Espere el resultado antes de cerrar el módulo.
