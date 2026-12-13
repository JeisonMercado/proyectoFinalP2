using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using GymReserve.BL;
using GymReserve.Entities;
namespace GymReserve.UI
{
using System.Drawing.Drawing2D;
internal static class Vista
{
    internal static readonly Color Tinta=Color.FromArgb(15,23,42),Azul=Color.FromArgb(37,99,235),
        Fondo=Color.FromArgb(248,250,252),Verde=Color.FromArgb(22,163,74),Rojo=Color.FromArgb(220,38,38);
    internal static Label Texto(string texto,int tam=11,int alto=45)
        => new Label{Text=texto,Font=new Font("Segoe UI",tam,FontStyle.Bold),Height=alto,
            Dock=DockStyle.Top,Padding=new Padding(18,0,0,0),TextAlign=ContentAlignment.MiddleLeft,ForeColor=Tinta};
    internal static void Error(Exception ex)=>MessageBox.Show(ex.Message,"GymReserve · Atención",MessageBoxButtons.OK,MessageBoxIcon.Warning);
    internal static void Aviso(string mensaje)=>MessageBox.Show(mensaje,"GymReserve",MessageBoxButtons.OK,MessageBoxIcon.Information);
    internal static void Intentar(Action tarea)
    {
        try{tarea();}catch(Exception e){Error(e);}
    }
    internal static void Al(this Button b,Action accion)=>b.Click+=(s,e)=>Intentar(accion);
    internal static void Pintar(Button b,Color color)
    {
        b.FlatStyle=FlatStyle.Flat;
        b.FlatAppearance.BorderSize=0;
        b.BackColor=color;
        b.ForeColor=Color.White;
        b.Cursor=Cursors.Hand;
        int w=b.Width,h=b.Height;
        using(var p=new GraphicsPath())
        {
            p.AddArc(0,0,14,14,180,90);
            p.AddArc(w-14,0,14,14,270,90);
            p.AddArc(w-14,h-14,14,14,0,90);
            p.AddArc(0,h-14,14,14,90,90);
            p.CloseFigure();
            b.Region=new Region(p);
        }
    }
    internal static void Estilo(Form f,Panel panel,string titulo,bool acceso=false,bool menu=false)
    {
        f.Text=acceso?titulo:"GymReserve   /   "+titulo;
        f.BackColor=Fondo;
        f.ForeColor=Tinta;
        panel.BackColor=menu?Tinta:Color.White;
        foreach(Button b in panel.Controls.OfType<Button>())
            Pintar(b,menu?Color.FromArgb(30,41,65):
                new[]{"guardar","activar","completar"}.Contains(b.Name)?Verde:
                new[]{"cancelar","desactivar"}.Contains(b.Name)?Rojo:Azul);
        if(acceso)
        {
            f.FormBorderStyle=FormBorderStyle.FixedSingle;
            f.MaximizeBox=false;
            f.ClientSize=new Size(460,530);
            panel.Dock=DockStyle.Fill;
        }
        else
        {
            f.MinimumSize=new Size(menu?990:1030,680);
            panel.AutoScroll=true;
        }
        var cab=Texto(titulo,16,58);
        cab.BackColor=Tinta;
        cab.ForeColor=Color.White;
        if(!menu) f.Controls.Add(cab);
        else cab.Dispose();
    }
    internal static void Llenar(ComboBox combo,IEnumerable<object> datos,string todos=null)
    {
        combo.Items.Clear();
        if(todos!=null) combo.Items.Add(todos);
        combo.Items.AddRange(datos.ToArray());
        if(combo.Items.Count>0) combo.SelectedIndex=0;
    }
}
internal sealed class Tabla<T>:Panel where T:class
{
    readonly DataGridView grid=new DataGridView();
    readonly TextBox filtro=new TextBox{Width=230};
    readonly Label pagina=new Label{AutoSize=true,Padding=new Padding(10,8,10,0)};
    List<T> datos=new List<T>();
    int indice;
    const int Cantidad=10;
    internal Tabla(Form ventana,bool buscar=true)
    {
        Dock=DockStyle.Fill;
        Padding=new Padding(18,8,18,12);
        var barra=new FlowLayoutPanel{Dock=DockStyle.Top,Height=46};
        if(buscar)
        {
            barra.Controls.Add(new Label{Text="Buscar",AutoSize=true,Padding=new Padding(0,7,6,0)});
            barra.Controls.Add(filtro);
            filtro.TextChanged+=(s,e)=>Mostrar(datos);
        }
        var anterior=new Button{Text="‹ Anterior",Size=new Size(110,32)};
        var siguiente=new Button{Text="Siguiente ›",Size=new Size(110,32)};
        Vista.Pintar(anterior,Vista.Tinta);
        Vista.Pintar(siguiente,Vista.Tinta);
        anterior.Al(()=>{indice--;Dibujar();});
        siguiente.Al(()=>{indice++;Dibujar();});
        barra.Controls.AddRange(new Control[]{anterior,pagina,siguiente});
        grid.Dock=DockStyle.Fill;
        grid.ReadOnly=true;
        grid.AllowUserToAddRows=grid.AllowUserToDeleteRows=grid.MultiSelect=grid.RowHeadersVisible=false;
        grid.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
        grid.BackgroundColor=Color.White;
        grid.BorderStyle=BorderStyle.None;
        grid.EnableHeadersVisualStyles=false;
        grid.ColumnHeadersDefaultCellStyle.BackColor=Vista.Tinta;
        grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White;
        grid.ColumnHeadersHeight=38;
        grid.RowTemplate.Height=35;
        grid.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor=Color.FromArgb(226,232,240);
        grid.AlternatingRowsDefaultCellStyle.BackColor=Vista.Fondo;
        grid.DefaultCellStyle.SelectionBackColor=Vista.Azul;
        grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        grid.DataBindingComplete+=(s,e)=>{
            foreach(DataGridViewColumn c in grid.Columns)
            {
                string n=c.Name;
                if(n.StartsWith("Id")){
                    c.Visible=n=="Id"+typeof(T).Name;
                    c.HeaderText="ID"; c.FillWeight=34;
                }
                if(n=="Correo") {c.Visible=typeof(T)==typeof(Usuario);c.FillWeight=155;}
                if(n=="FechaHora"||n=="Fin"){c.HeaderText=n=="Fin"?"Fin":"Inicio";c.DefaultCellStyle.Format="dd/MM/yyyy HH:mm";c.MinimumWidth=142;}
                if(n=="Precio"){c.DefaultCellStyle.Format="'RD$ '#,##0.00";c.MinimumWidth=105;}
                if(n=="Duracion"){c.HeaderText="Min";c.FillWeight=45;}
                if(n=="Descripcion"){c.HeaderText="Descripción";c.FillWeight=165;}
                if(n=="Estado" && typeof(T)!=typeof(Reserva)) c.HeaderText="Activo";
            }
        };
        Controls.Add(grid);
        Controls.Add(barra);
        ventana.Controls.Add(this);
        BringToFront();
    }
    internal T Elegido=>grid.CurrentRow?.DataBoundItem as T ?? throw new InvalidOperationException("Seleccione una fila.");
    internal void Mostrar(List<T> lista){datos=lista;indice=0;Dibujar();}
    void Dibujar()
    {
        var filas=datos.Where(x=>x.ToString().IndexOf(filtro.Text.Trim(),StringComparison.CurrentCultureIgnoreCase)>=0).ToList();
        int paginas=Math.Max(1,(filas.Count+Cantidad-1)/Cantidad);
        indice=Math.Min(Math.Max(0,indice),paginas-1);
        grid.DataSource=filas.Skip(indice*Cantidad).Take(Cantidad).ToList();
        pagina.Text=$"Página {indice+1} de {paginas}    ·    {filas.Count} registros";
    }
}
}

