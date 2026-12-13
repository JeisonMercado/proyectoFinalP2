using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GymReserve.Entities;
namespace GymReserve.DAL
{
using System.Linq;
public sealed class ReservaRepository:Conexion,IReservaRepository
{
    static Reserva Leer(DataRow r) => new Reserva{
        IdReserva=(int)r["IdReserva"],
        IdUsuario=(int)r["IdUsuario"],
        IdServicio=(int)r["IdServicio"],
        Cliente=(string)r["Cliente"],
        Servicio=(string)r["Servicio"],
        FechaHora=(DateTime)r["FechaHora"],
        Fin=(DateTime)r["Fin"],
        Duracion=(int)r["Duracion"],
        Precio=(decimal)r["Precio"],
        Estado=(string)r["Estado"],
        Correo=(string)r["Correo"]
    };
    static SqlParameter Dueno(int? id) => P("Propietario",SqlDbType.Int,id);
    public DataRow Resumen(int? usuario) => Ejecutar("EstadisticasDashboard",Dueno(usuario)).Rows[0];
    public List<Reserva> Listar(int? usuario) => Ejecutar("ListarReservas",Dueno(usuario)).Rows.Cast<DataRow>().Select(Leer).ToList();
    public List<Reserva> Reporte(int? usuario,int? servicio,DateTime? desde,DateTime? hasta,string estado)
        => Ejecutar("ReporteReservas",Dueno(usuario),P("Servicio",SqlDbType.Int,servicio),
            P("Desde",SqlDbType.Date,desde),P("Hasta",SqlDbType.Date,hasta),
            P("Estado",SqlDbType.NVarChar,estado,20)).Rows.Cast<DataRow>().Select(Leer).ToList();
    public Reserva Agendar(int id,int cliente,int servicio,DateTime inicio,bool guardar)
    {
        var lista=new List<SqlParameter>{P("Cliente",SqlDbType.Int,cliente),
            P("Servicio",SqlDbType.Int,servicio),P("Inicio",SqlDbType.DateTime,inicio)};
        if(id!=0) lista.Add(P("Id",SqlDbType.Int,id));
        var tabla=Ejecutar(!guardar?"VerificarDisponibilidad":id==0?"RegistrarReserva":"ModificarReserva",lista.ToArray());
        return guardar?Leer(tabla.Rows[0]):null;
    }
    public Reserva Estado(int id,int? usuario,string estado)
        => Leer(Ejecutar("EstadoReserva",P("Id",SqlDbType.Int,id),Dueno(usuario),P("Estado",SqlDbType.NVarChar,estado,20)).Rows[0]);
}
}
