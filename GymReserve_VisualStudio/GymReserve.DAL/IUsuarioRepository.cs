using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GymReserve.Entities;
namespace GymReserve.DAL
{
public interface IUsuarioRepository
{
    List<Usuario> Listar(int? id=null);
    void Guardar(Usuario x, string hash);
    void Estado(int id,bool activo);
    Usuario Buscar(string correo,out string hash);
}
}

