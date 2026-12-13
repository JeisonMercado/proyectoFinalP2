namespace GymReserve.UI
{
    partial class FrmRegistro
    {
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Label lblnombre;
        private System.Windows.Forms.TextBox nombre;
        private System.Windows.Forms.Label lblcorreo;
        private System.Windows.Forms.TextBox correo;
        private System.Windows.Forms.Label lblclave;
        private System.Windows.Forms.TextBox clave;
        private System.Windows.Forms.Label lblconfirmar;
        private System.Windows.Forms.TextBox confirmar;
        private System.Windows.Forms.Button guardar;

        private void InitializeComponent()
        {
            this.panel = new System.Windows.Forms.Panel();
            this.lblnombre = new System.Windows.Forms.Label();
            this.nombre = new System.Windows.Forms.TextBox();
            this.lblcorreo = new System.Windows.Forms.Label();
            this.correo = new System.Windows.Forms.TextBox();
            this.lblclave = new System.Windows.Forms.Label();
            this.clave = new System.Windows.Forms.TextBox();
            this.lblconfirmar = new System.Windows.Forms.Label();
            this.confirmar = new System.Windows.Forms.TextBox();
            this.guardar = new System.Windows.Forms.Button();
            this.panel.SuspendLayout();
            this.SuspendLayout();
            this.lblnombre.Name = "lblnombre";
            this.lblnombre.Location = new System.Drawing.Point(53, 75);
            this.lblnombre.Size = new System.Drawing.Size(350, 22);
            this.lblnombre.Text = "Nombre completo";
            this.panel.Controls.Add(this.lblnombre);
            this.nombre.Name = "nombre";
            this.nombre.Location = new System.Drawing.Point(53, 98);
            this.nombre.Size = new System.Drawing.Size(350, 30);
            this.nombre.Text = "";
            this.panel.Controls.Add(this.nombre);
            this.lblcorreo.Name = "lblcorreo";
            this.lblcorreo.Location = new System.Drawing.Point(53, 148);
            this.lblcorreo.Size = new System.Drawing.Size(350, 22);
            this.lblcorreo.Text = "Correo electrónico";
            this.panel.Controls.Add(this.lblcorreo);
            this.correo.Name = "correo";
            this.correo.Location = new System.Drawing.Point(53, 171);
            this.correo.Size = new System.Drawing.Size(350, 30);
            this.correo.Text = "";
            this.panel.Controls.Add(this.correo);
            this.lblclave.Name = "lblclave";
            this.lblclave.Location = new System.Drawing.Point(53, 221);
            this.lblclave.Size = new System.Drawing.Size(350, 22);
            this.lblclave.Text = "Contraseña (mín. 8)";
            this.panel.Controls.Add(this.lblclave);
            this.clave.Name = "clave";
            this.clave.Location = new System.Drawing.Point(53, 244);
            this.clave.Size = new System.Drawing.Size(350, 30);
            this.clave.Text = "";
            this.clave.UseSystemPasswordChar = true;
            this.panel.Controls.Add(this.clave);
            this.lblconfirmar.Name = "lblconfirmar";
            this.lblconfirmar.Location = new System.Drawing.Point(53, 294);
            this.lblconfirmar.Size = new System.Drawing.Size(350, 22);
            this.lblconfirmar.Text = "Repetir contraseña";
            this.panel.Controls.Add(this.lblconfirmar);
            this.confirmar.Name = "confirmar";
            this.confirmar.Location = new System.Drawing.Point(53, 317);
            this.confirmar.Size = new System.Drawing.Size(350, 30);
            this.confirmar.Text = "";
            this.confirmar.UseSystemPasswordChar = true;
            this.panel.Controls.Add(this.confirmar);
            this.guardar.Name = "guardar";
            this.guardar.Location = new System.Drawing.Point(53, 390);
            this.guardar.Size = new System.Drawing.Size(350, 41);
            this.guardar.Text = "Registrarme";
            this.panel.Controls.Add(this.guardar);
            this.panel.Name = "panel";
            this.panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel.Size = new System.Drawing.Size(460, 610);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(460, 610);
            this.Controls.Add(this.panel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmRegistro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GymReserve";
            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
