using System;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using GymReserve.BL;
using GymReserve.DAL;
using GymReserve.Entities;
using GymReserve.UI;
class Test
{
 static UsuarioBL u=new UsuarioBL();
 static ServicioBL s=new ServicioBL();
 static ReservaBL r=new ReservaBL();
 static ReporteBL rep=new ReporteBL();
 static void Ok(bool valor,string texto){if(!valor)throw new Exception(texto);Console.WriteLine("OK "+texto);}
 static void No(Action a,string texto){
  try{a();}catch(InvalidOperationException e){Ok(e.Message.IndexOf(texto,StringComparison.OrdinalIgnoreCase)>=0,e.Message);return;}
  throw new Exception("Aceptado: "+texto);
 }
 static void Admin(){u.Login("admin@gym.local","Admin123!");}
 static void Cliente(){u.Login("cliente@gym.local","Cliente123!");}
 static void Correo(Reserva x){
  var l=new TcpListener(IPAddress.Loopback,25256);l.Start();
  var receptor=Task.Run(()=>{
   using(var tcp=l.AcceptTcpClient())
   using(var stream=tcp.GetStream())
   using(var rd=new StreamReader(stream))
   using(var wr=new StreamWriter(stream){AutoFlush=true}){
    wr.WriteLine("220 prueba");
    string line,body="";bool data=false;
    while((line=rd.ReadLine())!=null){
     if(data&&line!="."){body+=line;continue;}
     if(line==".")data=false;
     if(line=="DATA"){wr.WriteLine("354 datos");data=true;}
     else if(line=="QUIT"){wr.WriteLine("221 fin");break;}
     else wr.WriteLine("250 OK");
    }
    return body;
   }
  });
  CorreoBL.Enviar(x,"confirmada").GetAwaiter().GetResult();
  Ok(receptor.Result.Contains(x.Correo),"SMTP local");l.Stop();
 }
 static System.Collections.Generic.IEnumerable<Control> Hijos(Control f){
  foreach(Control c in f.Controls){yield return c;foreach(var h in Hijos(c))yield return h;}
 }
 [STAThread] static int Main(){
 try{
  Application.EnableVisualStyles();
  No(()=>u.Login("admin@gym.local","incorrecta"),"incorrectos");
  Admin();Ok(Sesion.Actual.Admin,"Administrador");
  u.Registrar("Otro","otro@gym.local","Pruebas1!");
  No(()=>u.Registrar("Otro","OTRO@gym.local","Pruebas1!"),"existe");
  int otro=u.Listar().Single(a=>a.Nombre=="Otro").IdUsuario;
  u.Estado(otro,false);
  No(()=>u.Login("otro@gym.local","Pruebas1!"),"inactiva");
  Admin();
  s.Guardar(new Servicio{Nombre="Test",Precio=22,Duracion=60,Estado=true});
  var sv=s.Listar().Single(a=>a.Nombre=="Test");
  int id=sv.IdServicio;
  var t=DateTime.Today.AddDays(10).AddHours(9);
  No(()=>r.Agendar(0,otro,id,t,true),"activo");
  u.Estado(otro,true);
  var ajena=r.Agendar(0,otro,id,t.AddDays(2),true);
  Cliente();int yo=Sesion.Actual.Id;Ok(!Sesion.Actual.Admin,"Cliente");
  No(()=>u.Listar(),"restringido");No(()=>s.Estado(id,false),"restringido");
  No(()=>rep.Consultar(null,null,null,null,null),"restringido");
  No(()=>r.Cancelar(ajena.IdReserva),"ajena");
  No(()=>r.Agendar(ajena.IdReserva,yo,id,t,true),"cambio");
  No(()=>r.Agendar(0,otro,id,t,true),"cuenta");
  No(()=>r.Agendar(0,yo,id,DateTime.Now.AddMinutes(-5),true),"futuro");
  var x=r.Agendar(0,yo,id,t,true);
  Ok(r.Listar().Count==1,"Historial propio");
  No(()=>r.Completar(x.IdReserva),"restringido");
  No(()=>r.Agendar(0,yo,id,t,true),"ocupado");
  No(()=>r.Agendar(0,yo,id,t.AddMinutes(-30),true),"ocupado");
  No(()=>r.Agendar(0,yo,id,t.AddMinutes(30),true),"ocupado");
  var y=r.Agendar(0,yo,id,t.AddHours(1),true);
  Ok(y.FechaHora==x.Fin,"Consecutiva");
  r.Cancelar(y.IdReserva);
  Admin();sv.Precio=100;sv.Duracion=40;s.Guardar(sv);
  var z=r.Agendar(x.IdReserva,yo,id,t.AddMinutes(30),true);
  Ok(z.Precio==22&&z.Duracion==60&&z.FechaHora==t.AddMinutes(30),"Reprogramacion conserva valores");
  r.Cancelar(z.IdReserva);
  var nueva=r.Agendar(0,yo,id,t,true);
  Ok(nueva.Precio==100,"Liberacion y precio actualizado");
  r.Completar(nueva.IdReserva);
  s.Estado(id,false);No(()=>r.Agendar(0,yo,id,t,true),"inactivo");s.Estado(id,true);
  var barrera=new System.Threading.Barrier(2);
  Func<bool> carrera=()=>{
   barrera.SignalAndWait();
   try{new ReservaRepository().Agendar(0,yo,id,t.AddDays(1),true);return true;}
   catch(InvalidOperationException e){if(!e.Message.Contains("ocupado"))throw;return false;}
  };
  var a1=Task.Run(carrera);var a2=Task.Run(carrera);
  Ok(a1.Result!=a2.Result,"Concurrencia");
  var lista=rep.Consultar(yo,id,t.Date,t.Date,"Cancelada");
  Ok(lista.Count==2,"Filtros");
  rep.Exportar("obj/test.csv",lista);
  Ok(File.ReadAllLines("obj/test.csv").Length==3,"CSV");
  Correo(x);
  NoSmtp(x);
  foreach(Form f in new Form[]{new FrmLogin(),new FrmRegistro(),new FrmPrincipal(),new FrmUsuarios(),new FrmServicios(),new FrmReservas(),new FrmReportes()}){
   using(f){
    f.Opacity=0;f.ShowInTaskbar=false;f.Show();Application.DoEvents();
    if(f is FrmReportes) Ok(Hijos(f).OfType<Chart>().Count(c=>c.Series[0].Points.Count>0)==2,"Graficos");
    using(var b=new System.Drawing.Bitmap(f.Width,f.Height)){f.DrawToBitmap(b,f.ClientRectangle);b.Save("obj/"+f.Name+".png");}
    Console.WriteLine(f.Name+" "+string.Join(" ",f.Controls.Cast<Control>().Select(c=>c.Bounds.ToString())));
   }
  }
  return 0;
 }catch(Exception ex){Console.WriteLine(ex);return 1;}
 }
 static void NoSmtp(Reserva x){
  try{CorreoBL.Enviar(x,"cancelada").GetAwaiter().GetResult();}
  catch(System.Net.Mail.SmtpException){Ok(r.Listar().Count==5,"Fallo SMTP conserva datos");return;}
  throw new Exception("SMTP");
 }
}

