using System;
using System.Collections.Generic;
namespace GymReserve.Entities
{
public sealed class Usuario
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; }
    public string Correo { get; set; }
    public string Rol { get; set; }
    public bool Estado { get; set; }
    public override string ToString() => string.IsNullOrEmpty(Correo)?Nombre:Nombre+" · "+Correo;
}
}

