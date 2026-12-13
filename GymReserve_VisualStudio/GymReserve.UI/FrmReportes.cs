using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GymReserve.BL;
using GymReserve.Entities;
namespace GymReserve.UI
{
using System.Windows.Forms.DataVisualization.Charting;
public partial class FrmReportes:Form
{
    readonly ReporteBL negocio=new ReporteBL();
    readonly Tabla<Reserva> tabla;
    readonly Label resumen=Vista.Texto("",10,60);
    readonly Chart barras=new Chart{Dock=DockStyle.Fill},circular=new Chart{Dock=DockStyle.Fill};
    List<Reserva> datos=new List<Reserva>();
    public FrmReportes()
    {
        InitializeComponent();
        Vista.Estilo(this,panel,"Reportes   /   Actividad e ingresos");
        desde.ShowCheckBox=hasta.ShowCheckBox=true;
        var graficos=new TableLayoutPanel{Dock=DockStyle.Top,Height=205,ColumnCount=2,RowCount=1};
        graficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,60));
        graficos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,40));
        graficos.RowStyles.Add(new RowStyle(SizeType.Percent,100));
        graficos.Controls.Add(barras);
        graficos.Controls.Add(circular);
        Controls.Add(resumen);
        resumen.BringToFront();
        Controls.Add(graficos);
        graficos.BringToFront();
        tabla=new Tabla<Reserva>(this,false);
        consultar.Al(Consultar);
        limpiar.Al(Limpiar);
        exportar.Al(()=>{
            using(var d=new SaveFileDialog{Filter="Archivo CSV|*.csv",FileName="Reservas.csv"})
                if(d.ShowDialog()==DialogResult.OK) negocio.Exportar(d.FileName,datos);
        });
        Shown+=(s,e)=>Vista.Intentar(()=>{
            Vista.Llenar(cliente,new UsuarioBL().Listar(),"Todos los usuarios");
            Vista.Llenar(servicio,new ServicioBL().Listar(),"Todos los servicios");
            Vista.Llenar(estado,new[]{"Confirmada","Cancelada","Completada"},"Todos");
            Limpiar();
        });
    }
    void Limpiar()
    {
        desde.Checked=hasta.Checked=false;
        cliente.SelectedIndex=servicio.SelectedIndex=estado.SelectedIndex=0;
        Consultar();
    }
    void Consultar()
    {
        datos=negocio.Consultar((cliente.SelectedItem as Usuario)?.IdUsuario,(servicio.SelectedItem as Servicio)?.IdServicio,
            desde.Checked?desde.Value.Date:(DateTime?)null,hasta.Checked?hasta.Value.Date:(DateTime?)null,
            estado.SelectedIndex>0?estado.Text:null);
        tabla.Mostrar(datos);
        int n=datos.Count,c=datos.Count(x=>x.Estado=="Cancelada"),a=datos.Count(x=>x.Estado=="Confirmada");
        decimal ingresos=datos.Where(x=>x.Estado!="Cancelada").Sum(x=>x.Precio);
        resumen.Text=$"Total   {n}      •      Confirmadas   {a}      •      Canceladas   {c} ({(double)c/Math.Max(1,n):P1})      •      Completadas   {n-c-a}\nIngresos estimados   RD$ {ingresos:N2}";
        Graficar(barras,datos.GroupBy(x=>x.Servicio),false);
        Graficar(circular,datos.GroupBy(x=>x.Estado),true);
    }
    static void Graficar(Chart grafico,IEnumerable<IGrouping<string,Reserva>> grupos,bool pastel)
    {
        grafico.Series.Clear();
        grafico.ChartAreas.Clear();
        grafico.Titles.Clear();
        grafico.Legends.Clear();
        var area=grafico.ChartAreas.Add("Datos");
        area.AxisX.Interval=1;
        area.AxisX.MajorGrid.Enabled=false;
        area.AxisY.MajorGrid.LineColor=Color.Gainsboro;
        grafico.Titles.Add(pastel?"Reservas por estado":"Reservas por servicio");
        if(pastel) grafico.Legends.Add("Estados");
        var serie=grafico.Series.Add("Reservas");
        serie.ChartType=pastel?SeriesChartType.Pie:SeriesChartType.Bar;
        serie.IsValueShownAsLabel=true;
        foreach(var g in grupos)
        {
            var punto=serie.Points[serie.Points.AddXY(g.Key,g.Count())];
            punto.LegendText=g.Key;
            punto.Color=g.Key=="Cancelada"?Vista.Rojo:g.Key=="Completada"?Vista.Verde:Vista.Azul;
        }
    }
}
}

