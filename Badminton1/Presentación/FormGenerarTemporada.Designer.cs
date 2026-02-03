namespace Badminton.Presentación
{
    partial class FormGenerarTemporada
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblAño = new Label();
            lstDisponibles = new ListBox();
            lblDisponibles = new Label();
            btnAgregar = new Button();
            btnQuitar = new Button();
            lblSeleccionados = new Label();
            lstSeleccionados = new ListBox();
            btnGenerar = new Button();
            lblTorneos = new Label();
            checkBox1 = new CheckBox();
            label1 = new Label();
            lstTemporadas = new ListBox();
            label4 = new Label();
            numericUpDown1 = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // lblAño
            // 
            lblAño.AutoSize = true;
            lblAño.Location = new Point(216, 51);
            lblAño.Name = "lblAño";
            lblAño.Size = new Size(36, 20);
            lblAño.TabIndex = 0;
            lblAño.Text = "Año";
            lblAño.Click += lblAño_Click;
            // 
            // lstDisponibles
            // 
            lstDisponibles.FormattingEnabled = true;
            lstDisponibles.Location = new Point(195, 308);
            lstDisponibles.Margin = new Padding(3, 4, 3, 4);
            lstDisponibles.Name = "lstDisponibles";
            lstDisponibles.Size = new Size(195, 264);
            lstDisponibles.TabIndex = 2;
            lstDisponibles.SelectedIndexChanged += lstDisponibles_SelectedIndexChanged;
            // 
            // lblDisponibles
            // 
            lblDisponibles.AutoSize = true;
            lblDisponibles.Location = new Point(195, 284);
            lblDisponibles.Name = "lblDisponibles";
            lblDisponibles.Size = new Size(141, 20);
            lblDisponibles.TabIndex = 3;
            lblDisponibles.Text = "Torneos disponibles";
            lblDisponibles.Click += lblDisponibles_Click;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(427, 383);
            btnAgregar.Margin = new Padding(3, 4, 3, 4);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(86, 31);
            btnAgregar.TabIndex = 4;
            btnAgregar.Text = "añadir";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.Location = new Point(431, 441);
            btnQuitar.Margin = new Padding(3, 4, 3, 4);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(86, 31);
            btnQuitar.TabIndex = 5;
            btnQuitar.Text = "quitar";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // lblSeleccionados
            // 
            lblSeleccionados.AutoSize = true;
            lblSeleccionados.Location = new Point(608, 284);
            lblSeleccionados.Name = "lblSeleccionados";
            lblSeleccionados.Size = new Size(158, 20);
            lblSeleccionados.TabIndex = 6;
            lblSeleccionados.Text = "Torneos seleccionados";
            lblSeleccionados.Click += lblSeleccionados_Click;
            // 
            // lstSeleccionados
            // 
            lstSeleccionados.FormattingEnabled = true;
            lstSeleccionados.Location = new Point(608, 308);
            lstSeleccionados.Margin = new Padding(3, 4, 3, 4);
            lstSeleccionados.Name = "lstSeleccionados";
            lstSeleccionados.Size = new Size(215, 264);
            lstSeleccionados.TabIndex = 7;
            lstSeleccionados.SelectedIndexChanged += lstSeleccionados_SelectedIndexChanged;
            // 
            // btnGenerar
            // 
            btnGenerar.Location = new Point(195, 623);
            btnGenerar.Margin = new Padding(3, 4, 3, 4);
            btnGenerar.Name = "btnGenerar";
            btnGenerar.Size = new Size(86, 31);
            btnGenerar.TabIndex = 8;
            btnGenerar.Text = "Generar";
            btnGenerar.UseVisualStyleBackColor = true;
            btnGenerar.Click += btnGenerar_Click;
            // 
            // lblTorneos
            // 
            lblTorneos.AutoSize = true;
            lblTorneos.Location = new Point(205, 148);
            lblTorneos.Name = "lblTorneos";
            lblTorneos.Size = new Size(61, 20);
            lblTorneos.TabIndex = 9;
            lblTorneos.Text = "Torneos";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(205, 172);
            checkBox1.Margin = new Padding(3, 4, 3, 4);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(232, 24);
            checkBox1.TabIndex = 10;
            checkBox1.Text = "Selección aleatoria de torneos";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(431, 148);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 11;
            // 
            // lstTemporadas
            // 
            lstTemporadas.FormattingEnabled = true;
            lstTemporadas.Location = new Point(15, 72);
            lstTemporadas.Margin = new Padding(3, 4, 3, 4);
            lstTemporadas.Name = "lstTemporadas";
            lstTemporadas.Size = new Size(137, 224);
            lstTemporadas.TabIndex = 16;
            lstTemporadas.SelectedIndexChanged += lstTemporadas_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 48);
            label4.Name = "label4";
            label4.Size = new Size(141, 20);
            label4.TabIndex = 17;
            label4.Text = "Ediciones existentes";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(269, 51);
            numericUpDown1.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(150, 27);
            numericUpDown1.TabIndex = 18;
            // 
            // FormGenerarTemporada
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 723);
            Controls.Add(numericUpDown1);
            Controls.Add(label4);
            Controls.Add(lstTemporadas);
            Controls.Add(label1);
            Controls.Add(checkBox1);
            Controls.Add(lblTorneos);
            Controls.Add(btnGenerar);
            Controls.Add(lstSeleccionados);
            Controls.Add(lblSeleccionados);
            Controls.Add(btnQuitar);
            Controls.Add(btnAgregar);
            Controls.Add(lblDisponibles);
            Controls.Add(lstDisponibles);
            Controls.Add(lblAño);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormGenerarTemporada";
            Text = "Form1";
            Load += FormGenerarTemporada_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAño;
        private ListBox lstDisponibles;
        private Label lblDisponibles;
        private Button btnAgregar;
        private Button btnQuitar;
        private Label lblSeleccionados;
        private ListBox lstSeleccionados;
        private Button btnGenerar;
        private Label lblTorneos;
        private CheckBox checkBox1;
        private Label label1;
        private ListBox lstTemporadas;
        private Label label4;
        private NumericUpDown numericUpDown1;
    }
}
