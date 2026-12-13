using System;
using System.Collections.Generic;
using GymReserve.DAL;
using System.Linq;
using GymReserve.Entities;
namespace GymReserve.BL
{
using System.IO;
using System.Text;
public sealed class ReporteBL
{
    readonly IReservaRepository repo=new ReservaRepository();
    public List<Reserva> Consultar(int? usuario,int? servicio,DateTime? desde,DateTime? hasta,string estado)
    {
        SeguridadBL.Acceso(true);
        SeguridadBL.Exigir(!(desde>hasta),"La fecha inicial supera a la final.");
        return repo.Reporte(usuario,servicio,desde,hasta,estado);
    }
    static string Celda(string valor)
    {
        if("=+-@".Contains(valor.TrimStart().FirstOrDefault())) valor="'"+valor;
        return "\""+valor.Replace("\"","\"\"")+"\"";
    }
    public void Exportar(string ruta,List<Reserva> datos)
    {
        SeguridadBL.Acceso(true);
        using(var w=new StreamWriter(ruta,false,new UTF8Encoding(true)))
        {
            w.WriteLine("ID;Cliente;Correo;Servicio;Inicio;Fin;Minutos;Precio RD$;Estado");
            foreach(var r in datos)
                w.WriteLine("{0};{1};{2};{3};{4:yyyy-MM-dd HH:mm};{5:yyyy-MM-dd HH:mm};{6};{7:F2};{8}",
                    r.IdReserva,Celda(r.Cliente),Celda(r.Correo),Celda(r.Servicio),r.FechaHora,r.Fin,r.Duracion,r.Precio,r.Estado);
        }
    }
}
}
