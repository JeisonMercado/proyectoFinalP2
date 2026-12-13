using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GymReserve.Entities;
namespace GymReserve.DAL
{
using System.Linq;
public sealed class UsuarioRepository:Conexion,IUsuarioRepository
{
    static Usuario Leer(DataRow r) => new Usuario{
        IdUsuario=(int)r["IdUsuario"],Nombre=(string)r["Nombre"],Estado=(bool)r["Estado"],
        Correo=(string)r["Correo"],Rol=(string)r["Rol"]
    };
    public List<Usuario> Listar(int? id=null) => Ejecutar("ListarUsuarios",P("Id",SqlDbType.Int,id)).Rows.Cast<DataRow>().Select(Leer).ToList();
    public void Estado(int id,bool activo) => Ejecutar("CambiarEstadoUsuario",P("Id",SqlDbType.Int,id),P("Estado",SqlDbType.Bit,activo));
    public void Guardar(Usuario x, string hash)
    {
        var lista=new List<SqlParameter>{
            P("Nombre",SqlDbType.NVarChar,x.Nombre,100),P("Estado",SqlDbType.Bit,x.Estado),
            P("Correo",SqlDbType.NVarChar,x.Correo,120),P("Hash",SqlDbType.NVarChar,hash,256),
            P("Rol",SqlDbType.NVarChar,x.Rol,20)
        };
        if(x.IdUsuario!=0) lista.Add(P("Id",SqlDbType.Int,x.IdUsuario));
        Ejecutar((x.IdUsuario==0?"Registrar":"Actualizar")+"Usuario",lista.ToArray());
    }
    public Usuario Buscar(string correo,out string hash)
    {
        var filas=Ejecutar("Login",P("Correo",SqlDbType.NVarChar,correo,120)).Rows;
        hash=filas.Count==0?null:(string)filas[0]["Contraseña"];
        return filas.Count==0?null:Leer(filas[0]);
    }
}
}

