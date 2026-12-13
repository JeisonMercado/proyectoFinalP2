using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using GymReserve.Entities;
namespace GymReserve.DAL
{
public interface IReservaRepository
{
    List<Reserva> Listar(int? usuario);
    List<Reserva> Reporte(int? usuario,int? servicio,DateTime? desde,DateTime? hasta,string estado);
    Reserva Agendar(int id,int cliente,int servicio,DateTime inicio,bool guardar);
    Reserva Estado(int id,int? usuario,string estado);
    DataRow Resumen(int? usuario);
}
}
