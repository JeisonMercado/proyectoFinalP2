using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GymReserve.Entities;
namespace GymReserve.DAL
{
public interface IServicioRepository
{
    List<Servicio> Listar();
    void Guardar(Servicio x);
    void Estado(int id,bool activo);
    
}
}
