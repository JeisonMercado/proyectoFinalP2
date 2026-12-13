using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GymReserve.BL;
using GymReserve.Entities;
namespace GymReserve.UI
{
public partial class FrmPrincipal:Form
{
    readonly Sesion cuenta=Sesion.Actual;
    readonly TableLayoutPanel tarjetas=new TableLayoutPanel{Dock=DockStyle.Top,Height=127,ColumnCount=5,RowCount=1};
    readonly Tabla<Reserva> tabla;
    public FrmPrincipal()
    {
        InitializeComponent();
        Vista.Estilo(this,panel,"Resumen",false,true);
        foreach(Button b in panel.Controls.OfType<Button>()) b.Font=new Font("Segoe UI Symbol",11);
        var marca=Vista.Texto("GymReserve",18,74);
        marca.ForeColor=Color.White;
        panel.Controls.Add(marca);
        var perfil=Vista.Texto(cuenta.Nombre+"\n"+(cuenta.Admin?"Administrador":"Cliente"),10,68);
        perfil.ForeColor=Color.LightSteelBlue;
        panel.Controls.Add(perfil);
        perfil.BringToFront();
        usuarios.Visible=reportes.Visible=cuenta.Admin;
        if(!cuenta.Admin){servicios.Top=211;reservas.Top=267;salir.Top=323;}
        Vista.Pintar(inicio,Vista.Azul);
        inicio.Al(Actualizar);
        usuarios.Al(()=>Abrir(new FrmUsuarios()));
        servicios.Al(()=>Abrir(new FrmServicios()));
        reservas.Al(()=>Abrir(new FrmReservas()));
        reportes.Al(()=>Abrir(new FrmReportes()));
        salir.Al(Close);
        tabla=new Tabla<Reserva>(this,false);
        foreach(string nombre in new[]{"Reservas","Confirmadas","Canceladas","Ingresos est.","Servicios activos"})
        {
            tarjetas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,20));
            var tarjeta=new Panel{Dock=DockStyle.Fill,Margin=new Padding(6),BackColor=Color.White};
            tarjeta.Controls.Add(Vista.Texto("",13,55));
            tarjeta.Controls.Add(Vista.Texto(nombre,10,43));
            tarjetas.Controls.Add(tarjeta);
        }
        foreach(Control c in new Control[]{Vista.Texto("Vista general",20,76),tarjetas,Vista.Texto("Próximas reservas")})
        {
            Controls.Add(c);
            c.BringToFront();
        }
        tabla.BringToFront();
        Shown+=(s,e)=>Vista.Intentar(Actualizar);
    }
    void Abrir(Form ventana)
    {
        using(ventana) ventana.ShowDialog(this);
        Actualizar();
    }
    void Actualizar()
    {
        var bl=new ReservaBL();
        var fila=bl.Resumen();
        for(int i=0;i<5;i++)
        {
            var valor=tarjetas.Controls[i].Controls[0];
            valor.ForeColor=i==2?Vista.Rojo:i==1?Vista.Verde:Vista.Azul;
            valor.Text=i==3?"RD$ "+((decimal)fila[i]).ToString("N2"):fila[i].ToString();
        }
        tabla.Mostrar(bl.Listar().Where(x=>x.Estado=="Confirmada"&&x.FechaHora>DateTime.Now).OrderBy(x=>x.FechaHora).ToList());
    }
}
}

