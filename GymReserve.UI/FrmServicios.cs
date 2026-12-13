using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GymReserve.BL;
using GymReserve.Entities;
namespace GymReserve.UI
{
public partial class FrmServicios:Form
{
    readonly ServicioBL negocio=new ServicioBL();
    readonly Tabla<Servicio> tabla;
    int id;
    public FrmServicios()
    {
        InitializeComponent();
        Vista.Estilo(this,panel,"Servicios");
        tabla=new Tabla<Servicio>(this);
        nombre.MaxLength=100;
        descripcion.MaxLength=250;
        precio.Maximum=99999999.99m;
        precio.DecimalPlaces=2;
        duracion.Maximum=1440;
        duracion.Minimum=1;
        panel.Visible=Sesion.Actual.Admin;
        nuevo.Al(Limpiar);
        limpiar.Al(Limpiar);
        guardar.Al(()=>{
            negocio.Guardar(new Servicio{IdServicio=id,Nombre=nombre.Text,Estado=activo.Checked,
                Descripcion=descripcion.Text,Precio=precio.Value,Duracion=(int)duracion.Value});
            Cargar();
            Vista.Aviso("Cambios guardados.");
        });
        editar.Al(()=>{
            var x=tabla.Elegido;
            id=x.IdServicio;
            nombre.Text=x.Nombre;
            activo.Checked=x.Estado;
            descripcion.Text=x.Descripcion; precio.Value=x.Precio; duracion.Value=x.Duracion;
            guardar.Text="Guardar #"+id;
        });
        activar.Al(()=>Cambiar(true));
        desactivar.Al(()=>Cambiar(false));
        Shown+=(s,e)=>Vista.Intentar(Cargar);
    }
    void Cambiar(bool estado)
    {
        negocio.Estado(tabla.Elegido.IdServicio,estado);
        Cargar();
    }
    void Cargar(){tabla.Mostrar(negocio.Listar());Limpiar();}
    void Limpiar()
    {
        id=0;
        guardar.Text="Guardar";
        nombre.Clear();
        activo.Checked=true;
        descripcion.Clear(); precio.Value=0; duracion.Value=45;
        nombre.Focus();
    }
}
}
