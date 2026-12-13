using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GymReserve.Entities;
namespace GymReserve.DAL
{
using System.Configuration;
public abstract class Conexion
{
    protected static SqlParameter P(string nombre, SqlDbType tipo, object valor, int longitud=0)
        => new SqlParameter("@"+nombre,tipo,longitud){Value=valor??DBNull.Value};

    protected static DataTable Ejecutar(string procedimiento, params SqlParameter[] parametros)
    {
        try
        {
            using(var cn=new SqlConnection(ConfigurationManager.ConnectionStrings["Gym"].ConnectionString))
            using(var cmd=new SqlCommand("dbo.sp_"+procedimiento,cn))
            {
                cmd.CommandType=CommandType.StoredProcedure;
                cmd.Parameters.AddRange(parametros);
                cn.Open();
                using(var lector=cmd.ExecuteReader())
                {
                    var tabla=new DataTable();
                    if(lector.FieldCount>0) tabla.Load(lector);
                    return tabla;
                }
            }
        }
        catch(SqlException ex)
        {
            string mensaje=ex.Number>=50000?ex.Message:
                ex.Number==2627||ex.Number==2601?"El correo o nombre de servicio ya existe.":
                ex.Number==1205?"Operación concurrente. Inténtelo nuevamente.":
                "Error de SQL Server ("+ex.Number+"). Revise la instancia, la base y los permisos.";
            throw new InvalidOperationException(mensaje,ex);
        }
    }
}
}
