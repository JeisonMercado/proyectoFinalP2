using System;
using System.Collections.Generic;
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("GymReserve.BL")]
namespace GymReserve.Entities
{
public sealed class Sesion
{
    private Sesion() {}
    public static Sesion Actual { get; } = new Sesion();
    public int Id { get; private set; }
    public string Nombre { get; private set; }
    public bool Admin { get; private set; }
    internal void Abrir(Usuario u)
    {
        Id = u.IdUsuario;
        Nombre = u.Nombre;
        Admin = u.Rol == "Administrador";
    }
    public void Cerrar() { Id=0; Nombre=null; Admin=false; }
}
}

