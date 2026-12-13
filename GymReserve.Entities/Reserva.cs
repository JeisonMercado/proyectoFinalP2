using System;
using System.Collections.Generic;
namespace GymReserve.Entities
{
public sealed class Reserva
{
    public int IdReserva { get; set; }
    public int IdUsuario { get; set; }
    public int IdServicio { get; set; }
    public string Cliente { get; set; }
    public string Servicio { get; set; }
    public DateTime FechaHora { get; set; }
    public DateTime Fin { get; set; }
    public int Duracion { get; set; }
    public decimal Precio { get; set; }
    public string Estado { get; set; }
    public string Correo { get; set; }
    public override string ToString() => Cliente+" · "+Servicio;
}
}
