using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GymReserve.BL;
using GymReserve.Entities;
namespace GymReserve.UI
{
public partial class FrmReservas:Form
{
    readonly ReservaBL negocio=new ReservaBL();
    readonly Tabla<Reserva> tabla;
    readonly Label detalle=Vista.Texto("",10,40);
    readonly Sesion cuenta=Sesion.Actual;
    Reserva original;
    bool enviando;
    public FrmReservas()
    {
        InitializeComponent();
        Vista.Estilo(this,panel,"Reservas   /   Historial");
        Controls.Add(detalle);
        detalle.BringToFront();
        tabla=new Tabla<Reserva>(this);
        completar.Visible=cuenta.Admin;
        hora.Format=DateTimePickerFormat.Custom;
        hora.CustomFormat="HH:mm";
        hora.ShowUpDown=true;
        servicio.SelectedIndexChanged+=(s,e)=>Calcular();
        fecha.ValueChanged+=(s,e)=>Calcular();
        hora.ValueChanged+=(s,e)=>Calcular();
        nuevo.Al(Nueva);
        verificar.Al(()=>{Agendar(false);Vista.Aviso("Horario disponible en este momento.");});
        guardar.Al(()=>Notificar(Agendar(true),original==null?"confirmada":"reprogramada"));
        editar.Al(()=>{
            var r=tabla.Elegido;
            if(r.Estado!="Confirmada") throw new InvalidOperationException("Seleccione una reserva confirmada.");
            Nueva();
            servicio.SelectedItem=servicio.Items.Cast<Servicio>().FirstOrDefault(x=>x.IdServicio==r.IdServicio);
            cliente.SelectedItem=cliente.Items.Cast<Usuario>().FirstOrDefault(x=>x.IdUsuario==r.IdUsuario);
            if(servicio.SelectedIndex<0||cliente.SelectedIndex<0) throw new InvalidOperationException("Cliente o servicio inactivo.");
            original=r;
            fecha.Value=hora.Value=r.FechaHora;
            servicio.Enabled=cliente.Enabled=false;
            guardar.Text="Guardar #"+r.IdReserva;
            Calcular();
        });
        cancelar.Al(()=>{
            var r=tabla.Elegido;
            if(MessageBox.Show($"¿Cancelar {r.Servicio} del {r.FechaHora:g}?","Confirmación",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                Notificar(negocio.Cancelar(r.IdReserva),"cancelada");
        });
        completar.Al(()=>{negocio.Completar(tabla.Elegido.IdReserva);Cargar();});
        Shown+=(s,e)=>Vista.Intentar(Cargar);
        FormClosing+=(s,e)=>{if(enviando && e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
    }
    void Cargar()
    {
        Vista.Llenar(cliente,cuenta.Admin?new UsuarioBL().Listar().Where(x=>x.Estado&&x.Rol=="Cliente"):
            new[]{new Usuario{IdUsuario=cuenta.Id,Nombre=cuenta.Nombre}});
        Vista.Llenar(servicio,new ServicioBL().Listar().Where(x=>x.Estado));
        tabla.Mostrar(negocio.Listar());
        Nueva();
    }
    void Nueva()
    {
        original=null;
        cliente.Enabled=cuenta.Admin;
        servicio.Enabled=true;
        guardar.Text="Confirmar";
        fecha.Value=DateTime.Today.AddDays(1);
        hora.Value=DateTime.Today.AddHours(9);
        Calcular();
    }
    DateTime Inicio=>fecha.Value.Date.AddHours(hora.Value.Hour).AddMinutes(hora.Value.Minute);
    void Calcular()
    {
        var s=servicio.SelectedItem as Servicio;
        int min=original?.Duracion??s?.Duracion??0;
        detalle.Text=s==null?"Seleccione un servicio activo":
            $"RD$ {original?.Precio??s.Precio:N2}     •     {min} min     •     Finaliza el {Inicio.AddMinutes(min):dd/MM/yyyy HH:mm}";
    }
    Reserva Agendar(bool guardarCambio)=>negocio.Agendar(original?.IdReserva??0,
        (cliente.SelectedItem as Usuario)?.IdUsuario??0,(servicio.SelectedItem as Servicio)?.IdServicio??0,Inicio,guardarCambio);
    async void Notificar(Reserva r,string evento)
    {
        enviando=true;
        panel.Enabled=false;
        Vista.Intentar(Cargar);
        detalle.Text="Reserva "+evento+". Enviando correo…";
        try
        {
            await System.Threading.Tasks.Task.Run(()=>CorreoBL.Enviar(r,evento));
            Vista.Aviso("Reserva "+evento+". Correo enviado.");
        }
        catch(Exception)
        {
            Vista.Aviso("Reserva "+evento+". No se pudo enviar el correo. Revise la configuración SMTP.");
        }
        finally{enviando=false;panel.Enabled=true;Calcular();}
    }
}
}

