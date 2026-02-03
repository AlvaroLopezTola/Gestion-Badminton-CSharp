using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Badminton.Dominio;
using Badminton.Dominio.Badminton.Dominio;

namespace Badminton.Presentación
{
    public partial class FormGenerarTemporada : Form
    {
        private List<Torneo> torneosDisponibles;
        private List<Torneo> torneosSeleccionados;

        public FormGenerarTemporada()
        {
            InitializeComponent();
            torneosDisponibles = Torneo.LeerTodos();
            torneosSeleccionados = new List<Torneo>();
            CargarTorneosDisponibles();
            CargarTemporadasExistentes();
        }

        private void CargarTorneosDisponibles()
        {
            lstDisponibles.Items.Clear();
            foreach (var torneo in torneosDisponibles)
            {
                lstDisponibles.Items.Add(torneo);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (lstDisponibles.SelectedItem is Torneo torneo)
            {
                torneosDisponibles.Remove(torneo);
                torneosSeleccionados.Add(torneo);
                lstSeleccionados.Items.Add(torneo);
                lstDisponibles.Items.Remove(torneo);
            }
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (lstSeleccionados.SelectedItem is Torneo torneo)
            {
                torneosSeleccionados.Remove(torneo);
                torneosDisponibles.Add(torneo);
                lstDisponibles.Items.Add(torneo);
                lstSeleccionados.Items.Remove(torneo);
            }
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(numericUpDown1.Text, out int año) || torneosSeleccionados.Count < 4 || torneosSeleccionados.Count > 7)
            {
                MessageBox.Show("Introduce un año válido y selecciona entre 4 y 7 torneos.");
                return;
            }

            Temporada temporada = new Temporada(año);
            int orden = 1;

            foreach (var torneo in torneosSeleccionados)
            {
                EdicionTorneo ed = new EdicionTorneo(torneo, año);
                temporada.Ediciones.Add(ed);
                temporada.InsertarEdicion(ed);
                orden++;
            }

            MessageBox.Show("Temporada generada correctamente.");
            this.Close();
        }

        private void lstDisponibles_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lstSeleccionados_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtAño_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblAño_Click(object sender, EventArgs e)
        {

        }

        private void lblDisponibles_Click(object sender, EventArgs e)
        {

        }

        private void lblSeleccionados_Click(object sender, EventArgs e)
        {

        }

        private void FormGenerarTemporada_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                // Limpiar listas anteriores
                lstSeleccionados.Items.Clear();
                torneosSeleccionados.Clear();

                // Obtener cuántos torneos aleatorios se van a seleccionar (entre 4 y 7)
                Random rnd = new Random();
                int cantidad = rnd.Next(4, 8); // entre 4 y 7 inclusive

                // Mezclar lista disponible
                List<Torneo> copia = new List<Torneo>(torneosDisponibles);
                for (int i = copia.Count - 1; i > 0; i--)
                {
                    int j = rnd.Next(i + 1);
                    var tmp = copia[i];
                    copia[i] = copia[j];
                    copia[j] = tmp;
                }

                // Seleccionar los primeros "cantidad" torneos aleatoriamente
                for (int i = 0; i < cantidad && i < copia.Count; i++)
                {
                    Torneo torneo = copia[i];
                    torneosSeleccionados.Add(torneo);
                    lstSeleccionados.Items.Add(torneo);
                    torneosDisponibles.Remove(torneo);
                    lstDisponibles.Items.Remove(torneo); // Opcional: mantener sincronizado visualmente
                }

            }
            else
            {
                // Devolver los seleccionados a disponibles
                foreach (var torneo in torneosSeleccionados)
                {
                    torneosDisponibles.Add(torneo);
                    lstDisponibles.Items.Add(torneo);
                }

                torneosSeleccionados.Clear();
                lstSeleccionados.Items.Clear();
            }

        }
        private void CargarTemporadasExistentes()
        {
            lstTemporadas.Items.Clear();
            Temporada temp = new Temporada();
            List<Temporada> temporadas = temp.LeerTodasTemporadas();

            foreach (var t in temporadas)
            {
                lstTemporadas.Items.Add(t.Año);
            }
        }

        private void lstTemporadas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTemporadas.SelectedItem != null)
            {
                int añoSeleccionado = Convert.ToInt32(lstTemporadas.SelectedItem);
                numericUpDown1.Value = añoSeleccionado;
            }
        }
    }
}
