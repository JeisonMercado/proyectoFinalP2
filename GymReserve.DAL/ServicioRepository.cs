using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GymReserve.Entities;
namespace GymReserve.DAL
{
using System.Linq;
public sealed class ServicioRepository:Conexion,IServicioRepository
{
    static Servicio Leer(DataRow r) => new Servicio{
        IdServicio=(int)r["IdServicio"],Nombre=(string)r["Nombre"],Estado=(bool)r["Estado"],
        Descripcion=(string)r["Descripcion"],Precio=(decimal)r["Precio"],Duracion=(int)r["Duracion"]
    };
    public List<Servicio> Listar() => Ejecutar("ListarServicios").Rows.Cast<DataRow>().Select(Leer).ToList();
    public void Estado(int id,bool activo) => Ejecutar("CambiarEstadoServicio",P("Id",SqlDbType.Int,id),P("Estado",SqlDbType.Bit,activo));
    public void Guardar(Servicio x)
    {
        var lista=new List<SqlParameter>{
            P("Nombre",SqlDbType.NVarChar,x.Nombre,100),P("Estado",SqlDbType.Bit,x.Estado),
            P("Descripcion",SqlDbType.NVarChar,x.Descripcion,250),P("Duracion",SqlDbType.Int,x.Duracion),
            new SqlParameter("@Precio",SqlDbType.Decimal){Precision=10,Scale=2,Value=x.Precio}
        };
        if(x.IdServicio!=0) lista.Add(P("Id",SqlDbType.Int,x.IdServicio));
        Ejecutar((x.IdServicio==0?"Registrar":"Actualizar")+"Servicio",lista.ToArray());
    }
    
}
}
