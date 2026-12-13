using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GymReserve.BL;
using GymReserve.Entities;
namespace GymReserve.UI
{
public partial class FrmUsuarios:Form
{
    readonly UsuarioBL negocio=new UsuarioBL();
    readonly Tabla<Usuario> tabla;
    int id;
    public FrmUsuarios()
    {
        InitializeComponent();
        Vista.Estilo(this,panel,"Usuarios");
        tabla=new Tabla<Usuario>(this);
        nombre.MaxLength=100;
        correo.MaxLength=120;
        clave.MaxLength=128;
        rol.Items.AddRange(new object[]{"Cliente","Administrador"});
        nuevo.Al(Limpiar);
        limpiar.Al(Limpiar);
        guardar.Al(()=>{
            negocio.Guardar(new Usuario{IdUsuario=id,Nombre=nombre.Text,Estado=activo.Checked,
                Correo=correo.Text,Rol=rol.Text},clave.Text);
            Cargar();
            Vista.Aviso("Cambios guardados.");
        });
        editar.Al(()=>{
            var x=tabla.Elegido;
            id=x.IdUsuario;
            nombre.Text=x.Nombre;
            activo.Checked=x.Estado;
            correo.Text=x.Correo; rol.SelectedItem=x.Rol; clave.Clear();
            guardar.Text="Guardar #"+id;
        });
        activar.Al(()=>Cambiar(true));
        desactivar.Al(()=>Cambiar(false));
        Shown+=(s,e)=>Vista.Intentar(Cargar);
    }
    void Cambiar(bool estado)
    {
        negocio.Estado(tabla.Elegido.IdUsuario,estado);
        Cargar();
    }
    void Cargar(){tabla.Mostrar(negocio.Listar());Limpiar();}
    void Limpiar()
    {
        id=0;
        guardar.Text="Guardar";
        nombre.Clear();
        activo.Checked=true;
        correo.Clear(); clave.Clear(); rol.SelectedIndex=0;
        nombre.Focus();
    }
}
}
