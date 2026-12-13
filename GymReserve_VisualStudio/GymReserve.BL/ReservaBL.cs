using System;
using System.Collections.Generic;
using GymReserve.DAL;
using System.Linq;
using GymReserve.Entities;
namespace GymReserve.BL
{
using static SeguridadBL;
public sealed class ReservaBL
{
    readonly IReservaRepository repo=new ReservaRepository();
    static int? Propietario()
    {
        var s=Acceso();
        return s.Admin?(int?)null:s.Id;
    }
    public System.Data.DataRow Resumen()=>repo.Resumen(Propietario());
    public List<Reserva> Listar()=>repo.Listar(Propietario());
    public Reserva Agendar(int id,int cliente,int servicio,DateTime inicio,bool guardar)
    {
        var propio=Propietario();
        Exigir(!propio.HasValue||cliente==propio,"Solo puede reservar para su cuenta.");
        Exigir(cliente>0 && servicio>0 && id>=0,"Seleccione cliente y servicio.");
        Exigir(inicio>DateTime.Now,"El horario debe ser futuro.");
        return repo.Agendar(id,propio??cliente,servicio,inicio,guardar);
    }
    public Reserva Cancelar(int id)=>repo.Estado(id,Propietario(),"Cancelada");
    public Reserva Completar(int id){Acceso(true);return repo.Estado(id,null,"Completada");}
}
}
