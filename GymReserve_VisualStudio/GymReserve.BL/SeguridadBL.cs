using System;
using System.Collections.Generic;
using GymReserve.DAL;
using System.Linq;
using GymReserve.Entities;
namespace GymReserve.BL
{
using System.Security.Cryptography;
internal static class SeguridadBL
{
    internal static void Exigir(bool condicion,string mensaje)
    {
        if(!condicion) throw new InvalidOperationException(mensaje);
    }
    internal static Sesion Acceso(bool administrador=false)
    {
        var s=Sesion.Actual;
        Exigir(s.Id>0 && (!administrador||s.Admin),"Acceso restringido.");
        var usuario=new UsuarioRepository().Listar(s.Id).SingleOrDefault();
        Exigir(usuario!=null && usuario.Estado && (usuario.Rol=="Administrador")==s.Admin,
            "La cuenta cambió. Vuelva a iniciar sesión.");
        return s;
    }
    static byte[] Derivar(string clave,byte[] sal)
    {
        using(var k=new Rfc2898DeriveBytes(clave,sal,600000,HashAlgorithmName.SHA256))
            return k.GetBytes(32);
    }
    internal static string Crear(string clave)
    {
        Exigir(clave!=null && clave.Trim().Length>=8 && clave.Length<=128,"Use entre 8 y 128 caracteres de contraseña.");
        var sal=new byte[16];
        using(var rng=RandomNumberGenerator.Create()) rng.GetBytes(sal);
        return Convert.ToBase64String(sal)+"."+Convert.ToBase64String(Derivar(clave,sal));
    }
    internal static bool Verificar(string clave,string hash)
    {
        var partes=hash.Split('.');
        var bytes=Derivar(clave,Convert.FromBase64String(partes[0]));
        var esperado=Convert.FromBase64String(partes[1]);
        int diferencia=0;
        for(int i=0;i<32;i++) diferencia|=bytes[i]^esperado[i];
        return diferencia==0;
    }
}
}

