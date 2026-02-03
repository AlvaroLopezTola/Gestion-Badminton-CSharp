namespace Badminton.Presentación
{
    partial class FormInformes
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
            tabs = new TabControl();
            tabTorneos = new TabPage();
            lstGanadoras = new ListBox();
            Edición = new Label();
            label1 = new Label();
            lstPartidosTorneos = new ListBox();
            cmbAñoTorneo = new ComboBox();
            cmbTorneos = new ComboBox();
            tabJugadoras = new TabPage();
            lstResultadoTemporada = new ListBox();
            lstResultadoTorneo = new ListBox();
            cmbAñoTemporadaJugadora = new ComboBox();
            cmbTorneoJugadora = new ComboBox();
            cmbJugadoras = new ComboBox();
            tabTemporadas = new TabPage();
            dgvClasificacion = new DataGridView();
            Nombre = new DataGridViewTextBoxColumn();
            Puntos = new DataGridViewTextBoxColumn();
            TorneosGanados = new DataGridViewTextBoxColumn();
            FinalesDisputadas = new DataGridViewTextBoxColumn();
            cmbAñoTemporada = new ComboBox();
            tabs.SuspendLayout();
            tabTorneos.SuspendLayout();
            tabJugadoras.SuspendLayout();
            tabTemporadas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClasificacion).BeginInit();
            SuspendLayout();
            // 
            // tabs
            // 
            tabs.Controls.Add(tabTorneos);
            tabs.Controls.Add(tabJugadoras);
            tabs.Controls.Add(tabTemporadas);
            tabs.Location = new Point(11, 12);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(858, 565);
            tabs.TabIndex = 0;
            // 
            // tabTorneos
            // 
            tabTorneos.Controls.Add(lstGanadoras);
            tabTorneos.Controls.Add(Edición);
            tabTorneos.Controls.Add(label1);
            tabTorneos.Controls.Add(lstPartidosTorneos);
            tabTorneos.Controls.Add(cmbAñoTorneo);
            tabTorneos.Controls.Add(cmbTorneos);
            tabTorneos.Location = new Point(4, 29);
            tabTorneos.Name = "tabTorneos";
            tabTorneos.Padding = new Padding(3);
            tabTorneos.Size = new Size(850, 532);
            tabTorneos.TabIndex = 0;
            tabTorneos.Text = "PestañaTorneos";
            tabTorneos.UseVisualStyleBackColor = true;
            // 
            // lstGanadoras
            // 
            lstGanadoras.FormattingEnabled = true;
            lstGanadoras.Location = new Point(39, 137);
            lstGanadoras.Name = "lstGanadoras";
            lstGanadoras.Size = new Size(329, 344);
            lstGanadoras.TabIndex = 6;
            // 
            // Edición
            // 
            Edición.AutoSize = true;
            Edición.Location = new Point(440, 35);
            Edición.Name = "Edición";
            Edición.Size = new Size(58, 20);
            Edición.TabIndex = 5;
            Edición.Text = "Edición";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(39, 35);
            label1.Name = "label1";
            label1.Size = new Size(55, 20);
            label1.TabIndex = 4;
            label1.Text = "Torneo";
            // 
            // lstPartidosTorneos
            // 
            lstPartidosTorneos.FormattingEnabled = true;
            lstPartidosTorneos.Location = new Point(405, 137);
            lstPartidosTorneos.Name = "lstPartidosTorneos";
            lstPartidosTorneos.Size = new Size(420, 344);
            lstPartidosTorneos.TabIndex = 3;
            // 
            // cmbAñoTorneo
            // 
            cmbAñoTorneo.FormattingEnabled = true;
            cmbAñoTorneo.Location = new Point(440, 72);
            cmbAñoTorneo.Name = "cmbAñoTorneo";
            cmbAñoTorneo.Size = new Size(151, 28);
            cmbAñoTorneo.TabIndex = 1;
            cmbAñoTorneo.SelectedIndexChanged += cmbAñoTorneo_SelectedIndexChanged;
            // 
            // cmbTorneos
            // 
            cmbTorneos.FormattingEnabled = true;
            cmbTorneos.Location = new Point(39, 72);
            cmbTorneos.Name = "cmbTorneos";
            cmbTorneos.Size = new Size(151, 28);
            cmbTorneos.TabIndex = 0;
            cmbTorneos.SelectedIndexChanged += cmbTorneos_SelectedIndexChanged;
            // 
            // tabJugadoras
            // 
            tabJugadoras.Controls.Add(lstResultadoTemporada);
            tabJugadoras.Controls.Add(lstResultadoTorneo);
            tabJugadoras.Controls.Add(cmbAñoTemporadaJugadora);
            tabJugadoras.Controls.Add(cmbTorneoJugadora);
            tabJugadoras.Controls.Add(cmbJugadoras);
            tabJugadoras.Location = new Point(4, 29);
            tabJugadoras.Name = "tabJugadoras";
            tabJugadoras.Padding = new Padding(3);
            tabJugadoras.Size = new Size(850, 532);
            tabJugadoras.TabIndex = 1;
            tabJugadoras.Text = "PestañaJugadoras";
            tabJugadoras.UseVisualStyleBackColor = true;
            // 
            // lstResultadoTemporada
            // 
            lstResultadoTemporada.FormattingEnabled = true;
            lstResultadoTemporada.Location = new Point(458, 148);
            lstResultadoTemporada.Name = "lstResultadoTemporada";
            lstResultadoTemporada.Size = new Size(375, 344);
            lstResultadoTemporada.TabIndex = 4;
            lstResultadoTemporada.SelectedIndexChanged += cbAñoTemporadaJugadora_SelectedIndexChanged;
            // 
            // lstResultadoTorneo
            // 
            lstResultadoTorneo.FormattingEnabled = true;
            lstResultadoTorneo.Location = new Point(38, 148);
            lstResultadoTorneo.Name = "lstResultadoTorneo";
            lstResultadoTorneo.Size = new Size(309, 344);
            lstResultadoTorneo.TabIndex = 3;
            // 
            // cmbAñoTemporadaJugadora
            // 
            cmbAñoTemporadaJugadora.FormattingEnabled = true;
            cmbAñoTemporadaJugadora.Location = new Point(525, 93);
            cmbAñoTemporadaJugadora.Name = "cmbAñoTemporadaJugadora";
            cmbAñoTemporadaJugadora.Size = new Size(151, 28);
            cmbAñoTemporadaJugadora.TabIndex = 2;
            // 
            // cmbTorneoJugadora
            // 
            cmbTorneoJugadora.FormattingEnabled = true;
            cmbTorneoJugadora.Location = new Point(88, 93);
            cmbTorneoJugadora.Name = "cmbTorneoJugadora";
            cmbTorneoJugadora.Size = new Size(151, 28);
            cmbTorneoJugadora.TabIndex = 1;
            // 
            // cmbJugadoras
            // 
            cmbJugadoras.Location = new Point(318, 18);
            cmbJugadoras.Margin = new Padding(3, 4, 3, 4);
            cmbJugadoras.Name = "cmbJugadoras";
            cmbJugadoras.Size = new Size(138, 28);
            cmbJugadoras.TabIndex = 5;
            // 
            // tabTemporadas
            // 
            tabTemporadas.Controls.Add(dgvClasificacion);
            tabTemporadas.Controls.Add(cmbAñoTemporada);
            tabTemporadas.Location = new Point(4, 29);
            tabTemporadas.Name = "tabTemporadas";
            tabTemporadas.Padding = new Padding(3);
            tabTemporadas.Size = new Size(850, 532);
            tabTemporadas.TabIndex = 2;
            tabTemporadas.Text = "PestañaTemporadas";
            tabTemporadas.UseVisualStyleBackColor = true;
            // 
            // dgvClasificacion
            // 
            dgvClasificacion.ColumnHeadersHeight = 29;
            dgvClasificacion.Columns.AddRange(new DataGridViewColumn[] { Nombre, Puntos, TorneosGanados, FinalesDisputadas });
            dgvClasificacion.Location = new Point(190, 33);
            dgvClasificacion.Margin = new Padding(3, 4, 3, 4);
            dgvClasificacion.Name = "dgvClasificacion";
            dgvClasificacion.RowHeadersWidth = 51;
            dgvClasificacion.Size = new Size(506, 469);
            dgvClasificacion.TabIndex = 0;
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            Nombre.Width = 125;
            // 
            // Puntos
            // 
            Puntos.HeaderText = "Puntos";
            Puntos.MinimumWidth = 6;
            Puntos.Name = "Puntos";
            Puntos.Width = 125;
            // 
            // TorneosGanados
            // 
            TorneosGanados.HeaderText = "TorneosGanados";
            TorneosGanados.MinimumWidth = 6;
            TorneosGanados.Name = "TorneosGanados";
            TorneosGanados.Width = 125;
            // 
            // FinalesDisputadas
            // 
            FinalesDisputadas.HeaderText = "FinalesDisputadas";
            FinalesDisputadas.MinimumWidth = 6;
            FinalesDisputadas.Name = "FinalesDisputadas";
            FinalesDisputadas.Width = 125;
            // 
            // cmbAñoTemporada
            // 
            cmbAñoTemporada.FormattingEnabled = true;
            cmbAñoTemporada.Location = new Point(7, 33);
            cmbAñoTemporada.Name = "cmbAñoTemporada";
            cmbAñoTemporada.Size = new Size(151, 28);
            cmbAñoTemporada.TabIndex = 1;
            // 
            // FormInformes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(899, 592);
            Controls.Add(tabs);
            Name = "FormInformes";
            Text = "FormInformes";
            tabs.ResumeLayout(false);
            tabTorneos.ResumeLayout(false);
            tabTorneos.PerformLayout();
            tabJugadoras.ResumeLayout(false);
            tabTemporadas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClasificacion).EndInit();
            ResumeLayout(false);
        }

        #endregion
        // Torneos
        private ComboBox cbTorneos;
        private ComboBox cbAniosTorneo;
        private ListBox lstGanadoras;
        private ListBox lstPartidosTorneo;

        // Jugadoras
        private ComboBox cbJugadoras;
        private ComboBox cbTorneosJugadora;
        private ComboBox cbAniosTemporadaJugadora;
        private ListBox lstResultadosTorneo;
        private ListBox lstResultadosTemporada;

        // Temporadas
        private ComboBox cbAniosTemporada;
        private DataGridView dgvClasificacionTemporada;
        private TabControl tabs;
        private TabPage tabTorneos;
        private TabPage tabJugadoras;
        private TabPage tabTemporadas;
        private ListBox lstPartidosTorneos;

        private ComboBox cmbAñoTorneo;
        private ComboBox cmbTorneos;
        private ListBox lstResultadoTemporada;
        private ListBox lstResultadoTorneo;
        private ComboBox cmbAñoTemporadaJugadora;
        private ComboBox cmbTorneoJugadora;
        private ComboBox cmbJugadoras;
        private ComboBox cmbAñoTemporada;
        private Label Edición;
        private Label label1;
        private DataGridView dgvClasificacion;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Puntos;
        private DataGridViewTextBoxColumn TorneosGanados;
        private DataGridViewTextBoxColumn FinalesDisputadas;
    }
}