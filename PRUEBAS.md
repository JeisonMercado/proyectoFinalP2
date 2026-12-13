# Verificación de GymReserve

Se compiló GymReserve.sln en Release / Any CPU con MSBuild de Visual Studio 2022 Community, Microsoft.Net.Compilers.Toolset 4.8.0 y Microsoft.NETFramework.ReferenceAssemblies.net48 1.0.3 suministrados temporalmente a MSBuild porque faltaban los componentes del IDE. La recompilación terminó con código 0. Se ejecutó el SQL repetidamente sobre la instancia predeterminada local de SQL Server. Se ejecutó Pruebas/Ejecutar.ps1 contra Release con salida 0.

## Resultados observados

| N.º | Prueba | Resultado |
| --- | --- | --- |
| 1 | Compilación | Se generaron tres DLL y el ejecutable WinForms. |
| 2–3 | Inicio con las dos cuentas iniciales | Se comprobaron ambas claves y los dos roles a través de UsuarioBL. |
| 4–5 | Acceso inválido | Se rechazaron una contraseña errónea y una cuenta desactivada. |
| 6 | Registro | Alta de otro cliente, rechazo del mismo correo en mayúsculas y cambio de estado. |
| 7 | Servicios | Alta, modificación de precio y duración, desactivación y reactivación. |
| 8 | Reservas | Creación con cliente activo. Se rechazaron cliente y servicio inactivos. |
| 9–10 | Ocupación | Rechazo de duplicado y de solapamientos de 30 minutos por ambos extremos. |
| 11 | Pasado | Se rechazó un inicio cinco minutos anterior a la hora actual. |
| 12 | Reprogramación | Se aceptó desplazar 30 minutos una sesión de 60 minutos sobre su propio intervalo. Conservó precio y duración tras cambiar el catálogo. |
| 13 | Cancelación | Se reutilizó el intervalo cancelado y se comprobó el precio actualizado de la nueva reserva. |
| 14–15 | Permisos | Cliente sin acceso a usuarios, cambio de estado de servicios, reportes ni finalización. Se rechazaron cancelación y edición ajenas y asignación a terceros. El historial solo devolvió la fila propia. El administrador completó una cita. |
| 16 | Reportes | Cuatro filtros simultáneos con dos resultados y CSV de tres líneas incluida cabecera. |
| 17 | Gráficos | Se abrieron y renderizaron los siete formularios de manera programática. Se comprobaron series con puntos en ambos gráficos y se inspeccionaron capturas. |
| 18 | SMTP | Un receptor local de prueba aceptó el mensaje de confirmación. Sin receptor, se obtuvo una excepción SMTP y las cinco reservas siguieron registradas. |
| 19 | Consecutivas | La segunda reserva comenzó exactamente al terminar la primera. |
| 20 | Concurrencia | Dos tareas sincronizadas ejecutaron la misma alta a través de DAL. Una obtuvo la reserva y la otra recibió horario ocupado. |

## Repetir las pruebas

Compile Release, abra PowerShell en la carpeta de la solución y ejecute `.\Pruebas\Ejecutar.ps1 -Servidor .` o sustituya el punto por `.\SQLEXPRESS`. Requiere sqlcmd, permisos para crear y retirar una base temporal, escritorio Windows y puerto local 25256 libre. El script crea una base GymReserveQA con sufijo aleatorio, la retira al finalizar y deja capturas y CSV en obj. Los mensajes OK incluyen los rechazos esperados.

## Límites

No se automatizaron clics de principio a fin ni la edición visual en el IDE. Para revisión manual, siga el guion y pruebe también avanzar y retroceder con más de diez filas. No se verificó Gmail ni Papercut real ni la recepción de los tres eventos en una bandeja externa. El ensayo de concurrencia cubre dos peticiones, sin medir rendimiento bajo carga.
