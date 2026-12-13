using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GymReserve.BL;
using GymReserve.Entities;
namespace GymReserve.UI
{
using System.Threading.Tasks;
public partial class FrmLogin:Form
{
    public FrmLogin()
    {
        InitializeComponent();
        Vista.Estilo(this,panel,"GymReserve    /    Acceso",true);
        AcceptButton=entrar;
        mostrar.CheckedChanged+=(s,e)=>clave.UseSystemPasswordChar=!mostrar.Checked;
        registro.Al(()=>{using(var f=new FrmRegistro()) f.ShowDialog(this);});
        correo.MaxLength=120;
        clave.MaxLength=128;
        entrar.Click+=Procesar;
    }
    async void Procesar(object sender,EventArgs e)
    {
        string c=correo.Text,p=clave.Text;
        Enabled=false;
        try
        {
            await Task.Run(()=>new UsuarioBL().Login(c,p));
            clave.Clear();
            Hide();
            using(var f=new FrmPrincipal()) f.ShowDialog();
        }
        catch(Exception ex){Vista.Error(ex);}
        finally
        {
            Sesion.Actual.Cerrar(); Show();
            if(!IsDisposed) Enabled=true;
        }
    }
}
}
