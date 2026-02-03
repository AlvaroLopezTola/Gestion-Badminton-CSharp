namespace Badminton.Presentación
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnPais = new System.Windows.Forms.Button();
            this.btnJugadora = new System.Windows.Forms.Button();
            this.btnTorneo = new System.Windows.Forms.Button();
            this.btnEdicion = new System.Windows.Forms.Button();
            this.btnInformes = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnPais
            // 
            this.btnPais.Location = new System.Drawing.Point(73, 96);
            this.btnPais.Name = "btnPais";
            this.btnPais.Size = new System.Drawing.Size(167, 29);
            this.btnPais.TabIndex = 0;
            this.btnPais.Text = "GestionPais";
            this.btnPais.UseVisualStyleBackColor = true;
            this.btnPais.Click += new System.EventHandler(this.btnPais_Click);
            // 
            // btnJugadora
            // 
            this.btnJugadora.Location = new System.Drawing.Point(73, 160);
            this.btnJugadora.Name = "btnJugadora";
            this.btnJugadora.Size = new System.Drawing.Size(167, 29);
            this.btnJugadora.TabIndex = 1;
            this.btnJugadora.Text = "GestionJugadora";
            this.btnJugadora.UseVisualStyleBackColor = true;
            this.btnJugadora.Click += new System.EventHandler(this.btnJugadora_Click);
            // 
            // btnTorneo
            // 
            this.btnTorneo.Location = new System.Drawing.Point(73, 231);
            this.btnTorneo.Name = "btnTorneo";
            this.btnTorneo.Size = new System.Drawing.Size(167, 29);
            this.btnTorneo.TabIndex = 2;
            this.btnTorneo.Text = "GestionTorneo";
            this.btnTorneo.UseVisualStyleBackColor = true;
            this.btnTorneo.Click += new System.EventHandler(this.btnTorneo_Click);
            // 
            // btnEdicion
            // 
            this.btnEdicion.Location = new System.Drawing.Point(73, 292);
            this.btnEdicion.Name = "btnEdicion";
            this.btnEdicion.Size = new System.Drawing.Size(167, 29);
            this.btnEdicion.TabIndex = 3;
            this.btnEdicion.Text = "GestionEdicion";
            this.btnEdicion.UseVisualStyleBackColor = true;
            this.btnEdicion.Click += new System.EventHandler(this.btnEdicion_Click);
            // 
            // btnInformes
            // 
            this.btnInformes.Location = new System.Drawing.Point(73, 350);
            this.btnInformes.Name = "btnInformes";
            this.btnInformes.Size = new System.Drawing.Size(167, 29);
            this.btnInformes.TabIndex = 4;
            this.btnInformes.Text = "GestionInformes";
            this.btnInformes.UseVisualStyleBackColor = true;
            this.btnInformes.Click += new System.EventHandler(this.btnInformes_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnInformes);
            this.Controls.Add(this.btnEdicion);
            this.Controls.Add(this.btnTorneo);
            this.Controls.Add(this.btnJugadora);
            this.Controls.Add(this.btnPais);
            this.Name = "FormPrincipal";
            this.Text = "FormPrincipal";
            this.ResumeLayout(false);

        }

        #endregion

        private Button btnPais;
        private Button btnJugadora;
        private Button btnTorneo;
        private Button btnEdicion;
        private Button btnInformes;
    }
}