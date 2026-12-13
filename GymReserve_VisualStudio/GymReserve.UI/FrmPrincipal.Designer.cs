namespace GymReserve.UI
{
    partial class FrmPrincipal
    {
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Button inicio;
        private System.Windows.Forms.Button usuarios;
        private System.Windows.Forms.Button servicios;
        private System.Windows.Forms.Button reservas;
        private System.Windows.Forms.Button reportes;
        private System.Windows.Forms.Button salir;

        private void InitializeComponent()
        {
            this.panel = new System.Windows.Forms.Panel();
            this.inicio = new System.Windows.Forms.Button();
            this.usuarios = new System.Windows.Forms.Button();
            this.servicios = new System.Windows.Forms.Button();
            this.reservas = new System.Windows.Forms.Button();
            this.reportes = new System.Windows.Forms.Button();
            this.salir = new System.Windows.Forms.Button();
            this.panel.SuspendLayout();
            this.SuspendLayout();
            this.inicio.Name = "inicio";
            this.inicio.Location = new System.Drawing.Point(14, 155);
            this.inicio.Size = new System.Drawing.Size(190, 41);
            this.inicio.Text = "⌂  Resumen";
            this.panel.Controls.Add(this.inicio);
            this.usuarios.Name = "usuarios";
            this.usuarios.Location = new System.Drawing.Point(14, 211);
            this.usuarios.Size = new System.Drawing.Size(190, 41);
            this.usuarios.Text = "♙  Usuarios";
            this.panel.Controls.Add(this.usuarios);
            this.servicios.Name = "servicios";
            this.servicios.Location = new System.Drawing.Point(14, 267);
            this.servicios.Size = new System.Drawing.Size(190, 41);
            this.servicios.Text = "◆  Servicios";
            this.panel.Controls.Add(this.servicios);
            this.reservas.Name = "reservas";
            this.reservas.Location = new System.Drawing.Point(14, 323);
            this.reservas.Size = new System.Drawing.Size(190, 41);
            this.reservas.Text = "▣  Reservas";
            this.panel.Controls.Add(this.reservas);
            this.reportes.Name = "reportes";
            this.reportes.Location = new System.Drawing.Point(14, 379);
            this.reportes.Size = new System.Drawing.Size(190, 41);
            this.reportes.Text = "▥  Reportes";
            this.panel.Controls.Add(this.reportes);
            this.salir.Name = "salir";
            this.salir.Location = new System.Drawing.Point(14, 435);
            this.salir.Size = new System.Drawing.Size(190, 41);
            this.salir.Text = "↪  Cerrar sesión";
            this.panel.Controls.Add(this.salir);
            this.panel.Name = "panel";
            this.panel.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel.Size = new System.Drawing.Size(218, 750);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1220, 750);
            this.Controls.Add(this.panel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GymReserve";
            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
