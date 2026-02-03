namespace Badminton.Presentación
{
    partial class FormTemporadas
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
            lstTemporadas = new ListBox();
            btnGenerar = new Button();
            lstEdiciones = new ListBox();
            btnEliminar = new Button();
            lblCampeona = new Label();
            grpPartidos = new Panel();
            SuspendLayout();
            // 
            // lstTemporadas
            // 
            lstTemporadas.FormattingEnabled = true;
            lstTemporadas.Location = new Point(14, 37);
            lstTemporadas.Margin = new Padding(3, 4, 3, 4);
            lstTemporadas.Name = "lstTemporadas";
            lstTemporadas.Size = new Size(187, 224);
            lstTemporadas.TabIndex = 0;
            lstTemporadas.SelectedIndexChanged += lstTemporadas_SelectedIndexChanged;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(14, 297);
            btnGenerar.Margin = new Padding(3, 4, 3, 4);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(90, 31);
            btnGenerar.TabIndex = 1;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // lstEdiciones
            // 
            lstEdiciones.FormattingEnabled = true;
            lstEdiciones.Location = new Point(14, 356);
            lstEdiciones.Margin = new Padding(3, 4, 3, 4);
            lstEdiciones.Name = "lstEdiciones";
            lstEdiciones.Size = new Size(187, 224);
            lstEdiciones.TabIndex = 2;
            lstEdiciones.SelectedIndexChanged += lstEdiciones_SelectedIndexChanged;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(115, 297);
            btnEliminar.Margin = new Padding(3, 4, 3, 4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(86, 31);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblCampeona
            // 
            lblCampeona.AutoSize = true;
            lblCampeona.Location = new Point(768, 303);
            lblCampeona.Name = "lblCampeona";
            lblCampeona.Size = new Size(81, 20);
            lblCampeona.TabIndex = 5;
            lblCampeona.Text = "Campeona";
            lblCampeona.Click += lblCampeona_Click;
            // 
            // grpPartidos
            // 
            grpPartidos.AutoScroll = true;
            grpPartidos.BorderStyle = BorderStyle.FixedSingle;
            grpPartidos.Location = new Point(256, 35);
            grpPartidos.Margin = new Padding(3, 4, 3, 4);
            grpPartidos.Name = "grpPartidos";
            grpPartidos.Size = new Size(505, 549);
            grpPartidos.TabIndex = 6;
            grpPartidos.Paint += grpPartidos_Paint;
            // 
            // FormTemporadas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(grpPartidos);
            Controls.Add(lblCampeona);
            Controls.Add(btnEliminar);
            Controls.Add(lstEdiciones);
            Controls.Add(btnGenerar);
            Controls.Add(lstTemporadas);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormTemporadas";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstTemporadas;
        private Button btnGenerar;
        private ListBox lstEdiciones;
        private Button btnEliminar;
        private Label lblCampeona;
        private Panel grpPartidos;
    }
}