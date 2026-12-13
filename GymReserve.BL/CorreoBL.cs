using System;
using System.Collections.Generic;
using GymReserve.DAL;
using System.Linq;
using GymReserve.Entities;
namespace GymReserve.BL
{
using System.Threading.Tasks;
using System.Configuration;
using System.Net;
using System.Net.Mail;
public static class CorreoBL
{
    public static async Task Enviar(Reserva r,string evento)
    {
        var c=ConfigurationManager.AppSettings;
        using(var smtp=new SmtpClient(c["Host"],int.Parse(c["Puerto"])))
        using(var carta=new MailMessage(c["Remitente"],r.Correo))
        {
            smtp.EnableSsl=bool.Parse(c["TLS"]);
            if(!string.IsNullOrWhiteSpace(c["Cuenta"]))
                smtp.Credentials=new NetworkCredential(c["Cuenta"],Environment.GetEnvironmentVariable("GYM_SMTP_CLAVE")??c["Clave"]);
            carta.Subject="GymReserve · Reserva "+evento;
            carta.Body=$"Hola, {r.Cliente}.\r\nServicio: {r.Servicio}\r\nInicio: {r.FechaHora:dd/MM/yyyy HH:mm}\r\nFin: {r.Fin:dd/MM/yyyy HH:mm}\r\nDuración: {r.Duracion} min\r\nPrecio: RD$ {r.Precio:N2}\r\nEstado: {r.Estado}";
            await smtp.SendMailAsync(carta).ConfigureAwait(false);
        }
    }
}
}
