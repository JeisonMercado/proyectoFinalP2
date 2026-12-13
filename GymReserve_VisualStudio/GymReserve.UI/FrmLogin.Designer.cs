namespace GymReserve.UI
{
    partial class FrmLogin
    {
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.Label lblcorreo;
        private System.Windows.Forms.TextBox correo;
        private System.Windows.Forms.Label lblclave;
        private System.Windows.Forms.TextBox clave;
        private System.Windows.Forms.CheckBox mostrar;
        private System.Windows.Forms.Button entrar;
        private System.Windows.Forms.Button registro;

        private void InitializeComponent()
        {
            this.panel = new System.Windows.Forms.Panel();
            this.lblcorreo = new System.Windows.Forms.Label();
            this.correo = new System.Windows.Forms.TextBox();
            this.lblclave = new System.Windows.Forms.Label();
            this.clave = new System.Windows.Forms.TextBox();
            this.mostrar = new System.Windows.Forms.CheckBox();
            this.entrar = new System.Windows.Forms.Button();
            this.registro = new System.Windows.Forms.Button();
            this.panel.SuspendLayout();
            this.SuspendLayout();
            this.lblcorreo.Name = "lblcorreo";
            this.lblcorreo.Location = new System.Drawing.Point(53, 75);
            this.lblcorreo.Size = new System.Drawing.Size(350, 22);
            this.lblcorreo.Text = "Correo electrónico";
            this.panel.Controls.Add(this.lblcorreo);
            this.correo.Name = "correo";
            this.correo.Location = new System.Drawing.Point(53, 98);
            this.correo.Size = new System.Drawing.Size(350, 30);
            this.correo.Text = "";
            this.panel.Controls.Add(this.correo);
            this.lblclave.Name = "lblclave";
            this.lblclave.Location = new System.Drawing.Point(53, 148);
            this.lblclave.Size = new System.Drawing.Size(350, 22);
            this.lblclave.Text = "Contraseña";
            this.panel.Controls.Add(this.lblclave);
            this.clave.Name = "clave";
            this.clave.Location = new System.Drawing.Point(53, 171);
            this.clave.Size = new System.Drawing.Size(350, 30);
            this.clave.Text = "";
            this.clave.UseSystemPasswordChar = true;
            this.panel.Controls.Add(this.clave);
            this.mostrar.Name = "mostrar";
            this.mostrar.Location = new System.Drawing.Point(53, 244);
            this.mostrar.Size = new System.Drawing.Size(350, 30);
            this.mostrar.Text = "Mostrar contraseña";
            this.panel.Controls.Add(this.mostrar);
            this.entrar.Name = "entrar";
            this.entrar.Location = new System.Drawing.Point(53, 296);
            this.entrar.Size = new System.Drawing.Size(350, 41);
            this.entrar.Text = "Iniciar sesión";
            this.panel.Controls.Add(this.entrar);
            this.registro.Name = "registro";
            this.registro.Location = new System.Drawing.Point(53, 348);
            this.registro.Size = new System.Drawing.Size(350, 41);
            this.registro.Text = "Crear cuenta";
            this.panel.Controls.Add(this.registro);
            this.panel.Name = "panel";
            this.panel.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel.Size = new System.Drawing.Size(460, 610);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(460, 610);
            this.Controls.Add(this.panel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GymReserve";
            this.panel.ResumeLayout(false);
            this.panel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
