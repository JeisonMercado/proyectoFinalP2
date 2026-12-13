using System;
using System.Collections.Generic;
using GymReserve.DAL;
using System.Linq;
using GymReserve.Entities;
namespace GymReserve.BL
{
using static SeguridadBL;
public sealed class ServicioBL
{
    readonly IServicioRepository repo=new ServicioRepository();
    public List<Servicio> Listar()
    {
        bool admin=Acceso().Admin;
        return repo.Listar().Where(x=>admin||x.Estado).ToList();
    }
    public void Guardar(Servicio s)
    {
        Acceso(true);
        s.Nombre=(s.Nombre??"").Trim();
        s.Descripcion=s.Descripcion??"";
        Exigir(s.Nombre.Length>0 && s.Nombre.Length<=100 && s.Descripcion.Length<=250,"Revise el nombre y la descripción.");
        Exigir(s.Precio>=0 && s.Precio<=99999999.99m && s.Duracion>=1 && s.Duracion<=1440,"Precio o duración fuera del rango permitido.");
        repo.Guardar(s);
    }
    public void Estado(int id,bool activo){Acceso(true);repo.Estado(id,activo);}
}
}
