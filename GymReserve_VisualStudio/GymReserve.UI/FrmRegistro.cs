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
public partial class FrmRegistro:Form
{
    public FrmRegistro()
    {
        InitializeComponent();
        Vista.Estilo(this,panel,"GymReserve    /    Registro",true);
        AcceptButton=guardar;
        nombre.MaxLength=100;
        correo.MaxLength=120;
        clave.MaxLength=128;
        guardar.Click+=Procesar;
    }
    async void Procesar(object sender,EventArgs e)
    {
        string c=correo.Text,p=clave.Text,n=nombre.Text;
        Enabled=false;
        try
        {
            if(p!=confirmar.Text) throw new InvalidOperationException("Las contraseñas no coinciden.");
            await Task.Run(()=>new UsuarioBL().Registrar(n,c,p));
            Vista.Aviso("Cuenta creada. Ya puede iniciar sesión.");
            Close();
        }
        catch(Exception ex){Vista.Error(ex);}
        finally
        {
            
            if(!IsDisposed) Enabled=true;
        }
    }
}
}
