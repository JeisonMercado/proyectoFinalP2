using System;
using System.Collections.Generic;
using GymReserve.DAL;
using System.Linq;
using GymReserve.Entities;
namespace GymReserve.BL
{
using static SeguridadBL;
public sealed class UsuarioBL
{
    readonly IUsuarioRepository repo=new UsuarioRepository();
    static string Correo(string texto)
    {
        string c=(texto??"").Trim();
        try { if(c.Length<=120 && new System.Net.Mail.MailAddress(c).Address==c) return c; }
        catch(FormatException) {}
        catch(ArgumentException) {}
        throw new InvalidOperationException("Introduzca un correo válido.");
    }
    public void Login(string correo,string clave)
    {
        Sesion.Actual.Cerrar();
        Exigir(!string.IsNullOrEmpty(clave) && clave.Length<=128,"Introduzca la contraseña.");
        string hash;
        var u=repo.Buscar(Correo(correo),out hash);
        Exigir(u!=null && Verificar(clave,hash),"Correo o contraseña incorrectos.");
        Exigir(u.Estado,"Cuenta inactiva. Contacte con administración.");
        Sesion.Actual.Abrir(u);
    }
    public List<Usuario> Listar(){Acceso(true); return repo.Listar();}
    public void Registrar(string nombre,string correo,string clave)
        => Persistir(new Usuario{Nombre=nombre,Correo=correo,Rol="Cliente",Estado=true},clave);
    public void Guardar(Usuario u,string clave)
    {
        var s=Acceso(true);
        Exigir(u.IdUsuario!=s.Id || (u.Estado && u.Rol=="Administrador"),"Conserve su propio acceso administrativo.");
        Persistir(u,clave);
    }
    void Persistir(Usuario u,string clave)
    {
        u.Nombre=(u.Nombre??"").Trim();
        Exigir(u.Nombre.Length>0 && u.Nombre.Length<=100,"Nombre obligatorio de hasta 100 caracteres.");
        Exigir(u.Rol=="Administrador"||u.Rol=="Cliente","Rol inválido.");
        u.Correo=Correo(u.Correo);
        repo.Guardar(u,u.IdUsuario!=0 && string.IsNullOrEmpty(clave)?null:Crear(clave));
    }
    public void Estado(int id,bool activo)
    {
        Exigir(Acceso(true).Id!=id,"No puede cambiar su propio estado.");
        repo.Estado(id,activo);
    }
}
}
