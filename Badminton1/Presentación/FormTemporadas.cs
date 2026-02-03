using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Badminton.Dominio;
using Badminton.Dominio.Badminton.Dominio;

namespace Badminton.Presentación
{
    public partial class FormTemporadas : Form
    {
        public FormTemporadas()
        {
            InitializeComponent();
            CargarTemporadas();
        }

        private void CargarTemporadas()
        {
            lstTemporadas.Items.Clear();
            Temporada temp = new Temporada();
            List<Temporada> temporadas = temp.LeerTodasTemporadas();

            foreach (Temporada t in temporadas)
            {
                lstTemporadas.Items.Add(t.Año);
            }
        }

        private void lstTemporadas_SelectedIndexChanged(object sender, EventArgs e)
        {
            lstEdiciones.Items.Clear();
            grpPartidos.Controls.Clear();
            lblCampeona.Text = "";

            if (lstTemporadas.SelectedItem != null)
            {
                int año = Convert.ToInt32(lstTemporadas.SelectedItem);
                Temporada temporada = new Temporada(año);
                temporada.LeerTemporada();

                foreach (EdicionTorneo ed in temporada.Ediciones)
                {
                    lstEdiciones.Items.Add(ed);
                }
            }
        }

        private void lstEdiciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            grpPartidos.Controls.Clear();
            lblCampeona.Text = "";

            if (lstEdiciones.SelectedItem is EdicionTorneo edicion)
            {
                PartidoDAO dao = new PartidoDAO();
                List<Partido> partidos = dao.LeerPartidosDeEdicion(edicion);

                // Si no hay partidos, simularlos
                if (partidos.Count == 0)
                {
                    List<Jugadora> jugadoras = Jugadora.LeerTodas();
                    var random = new Random();
                    List<Jugadora> seleccionadas = new List<Jugadora>();

                    while (seleccionadas.Count < 8)
                    {
                        var candidata = jugadoras[random.Next(jugadoras.Count)];
                        if (!seleccionadas.Contains(candidata))
                            seleccionadas.Add(candidata);
                    }

                    // Cuartos de final
                    List<Partido> cuartos = new List<Partido>();
                    for (int i = 0; i < 4; i++)
                    {
                        var p = Partido.Simular(edicion, seleccionadas[2 * i], seleccionadas[2 * i + 1], "Cuartos");
                        dao.InsertarPartido(p);
                        cuartos.Add(p);
                    }

                    // Semifinales
                    List<Partido> semis = new List<Partido>();
                    for (int i = 0; i < 2; i++)
                    {
                        var p = Partido.Simular(edicion, cuartos[2 * i].Ganadora, cuartos[2 * i + 1].Ganadora, "Semis");
                        dao.InsertarPartido(p);
                        semis.Add(p);
                    }

                    // Final
                    var final = Partido.Simular(edicion, semis[0].Ganadora, semis[1].Ganadora, "Final");
                    dao.InsertarPartido(final);

                    partidos = dao.LeerPartidosDeEdicion(edicion);
                }

                int y = 10;
                foreach (var p in partidos)
                {
                    GroupBox gb = new GroupBox();
                    gb.Width = 410;
                    gb.Height = 100;
                    gb.Top = y;
                    gb.Left = 10;
                    gb.Text = p.Ronda;

                    string nombre1 = p.Jugadora1 != null ? p.Jugadora1.Nombre : "¿?";
                    string nombre2 = p.Jugadora2 != null ? p.Jugadora2.Nombre : "¿?";
                    string ganadora = p.Ganadora != null ? p.Ganadora.Nombre : "¿?";

                    Label lblJugadoras = new Label();
                    lblJugadoras.Text = $"{nombre1} vs {nombre2}";
                    lblJugadoras.AutoSize = true;
                    lblJugadoras.Top = 15;
                    lblJugadoras.Left = 10;

                    Label lblSets = new Label();
                    lblSets.Text = $"Sets: {p.SetsJ1[0]}-{p.SetsJ2[0]}, {p.SetsJ1[1]}-{p.SetsJ2[1]}, {p.SetsJ1[2]}-{p.SetsJ2[2]}";
                    lblSets.AutoSize = true;
                    lblSets.Top = 40;
                    lblSets.Left = 10;

                    Label lblGanadora = new Label();
                    lblGanadora.Text = $"Ganadora: {ganadora}";
                    lblGanadora.AutoSize = true;
                    lblGanadora.Top = 65;
                    lblGanadora.Left = 10;

                    gb.Controls.Add(lblJugadoras);
                    gb.Controls.Add(lblSets);
                    gb.Controls.Add(lblGanadora);
                    grpPartidos.Controls.Add(gb);

                    y += gb.Height + 5;
                }

                // Mostrar campeona (final)
                Partido partidoFinal = partidos.Find(p => p.Ronda == "Final");
                if (partidoFinal != null && partidoFinal.Ganadora != null)
                    lblCampeona.Text = "Campeona: " + partidoFinal.Ganadora.Nombre;
                else
                    lblCampeona.Text = "Campeona: ¿?";
            }
        }



        private void btnGenerar_Click(object sender, EventArgs e)
        {
            FormGenerarTemporada form = new FormGenerarTemporada();
            form.ShowDialog();
            CargarTemporadas();
        }

        private void lblCampeona_Click(object sender, EventArgs e)
        {
        }

        private void grpPartidos_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstTemporadas.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una temporada para eliminar.");
                return;
            }

            int año = Convert.ToInt32(lstTemporadas.SelectedItem);
            Temporada temporada = new Temporada(año);

            DialogResult resultado = MessageBox.Show(
                $"¿Estás seguro de que quieres eliminar la temporada {año}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resultado == DialogResult.Yes)
            {
                //  ELIMINAR PARTIDOS Y PLAYS ANTES de llamar al método Eliminar()
                TemporadaDAO dao = new TemporadaDAO();
                temporada.LeerTemporada(); //  carga las ediciones

                foreach (var ed in temporada.Ediciones)
                {
                    dao.EliminarEdicion(ed); //  borra Plays, Matches y luego Edition
                }

                
                temporada.EliminarTemporada();

                MessageBox.Show("Temporada eliminada correctamente.");

                CargarTemporadas();      // Recargar lista de temporadas
                lstEdiciones.Items.Clear();
            }
        }
    }
}