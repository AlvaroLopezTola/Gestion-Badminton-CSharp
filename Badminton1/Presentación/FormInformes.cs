using Badminton.Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace Badminton.Presentación
{
    public partial class FormInformes : Form
    {


        public FormInformes()
        {
            InitializeComponent();



            CargarTorneos();
            CargarJugadoras();
            CargarAnios();
            CargarAñosTemporada();

            cmbTorneos.SelectedIndexChanged += cmbTorneos_SelectedIndexChanged;
            cmbAñoTorneo.SelectedIndexChanged += cmbAñoTorneo_SelectedIndexChanged;
            cmbTorneoJugadora.SelectedIndexChanged += cbTorneoJugadora_SelectedIndexChanged;
            cmbAñoTemporadaJugadora.SelectedIndexChanged += cbAñoTemporadaJugadora_SelectedIndexChanged;
            cmbAñoTemporada.SelectedIndexChanged += cmbAñoTemporada_SelectedIndexChanged;
            cmbTorneos.SelectedIndexChanged += cmbTorneos_SelectedIndexChanged;

        }

        // ---------------------- TORNEOS ----------------------

        private void cmbTorneos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTorneos.SelectedItem is Torneo torneo)
            {
                var dao = new TorneoDAO();
                var ganadoras = dao.ObtenerGanadorasPorTorneo(torneo.Id);
                lstGanadoras.Items.Clear();
                foreach (var g in ganadoras)
                    lstGanadoras.Items.Add(g);

                var ediciones = new TemporadaDAO().ObtenerEdicionesPorTorneo(torneo.Id);
                cmbAñoTorneo.DataSource = null;

                if (ediciones.Count > 0)
                {
                    cmbAñoTorneo.DataSource = ediciones;
                    cmbAñoTorneo.SelectedIndex = 0;
                    cmbAñoTorneo_SelectedIndexChanged(cmbAñoTorneo, EventArgs.Empty);
                }
                else
                {
                    lstPartidosTorneos.Items.Clear();
                    MessageBox.Show("Este torneo aún no tiene ediciones.");
                }
            }
        }

        private void cmbAñoTorneo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTorneos.SelectedItem is Torneo torneo && cmbAñoTorneo.SelectedItem is int año)
            {
                lstPartidosTorneos.Items.Clear();
                var partidos = new PartidoDAO().ObtenerPartidosPorTorneoYAnio(torneo.Id, año);
                foreach (var p in partidos)
                {
                    string nombre1 = p.Jugadora1?.Nombre ?? "¿?";
                    string nombre2 = p.Jugadora2?.Nombre ?? "¿?";
                    string resultado = $"{p.Ronda}: {nombre1} vs {nombre2} | " +
                                       $"{p.SetsJ1[0]}-{p.SetsJ2[0]}, {p.SetsJ1[1]}-{p.SetsJ2[1]}, {p.SetsJ1[2]}-{p.SetsJ2[2]}";
                    lstPartidosTorneos.Items.Add(resultado);
                }
            }
        }

        // ---------------------- JUGADORAS ----------------------

        private void cbTorneoJugadora_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbJugadoras.SelectedItem is Jugadora jugadora && cmbTorneoJugadora.SelectedItem is Torneo torneo)
            {
                lstResultadoTorneo.Items.Clear();
                var partidos = new PartidoDAO().ObtenerPartidosDeJugadoraEnTorneo(jugadora.Id, torneo.Id);
                foreach (var p in partidos)
                {
                    string rival = (p.Jugadora1.Id == jugadora.Id) ? p.Jugadora2.Nombre : p.Jugadora1.Nombre;
                    string resultado = $"{p.Año} - {p.Ronda} vs {rival} | " +
                                       $"{p.SetsJ1[0]}-{p.SetsJ2[0]}, {p.SetsJ1[1]}-{p.SetsJ2[1]}, {p.SetsJ1[2]}-{p.SetsJ2[2]}";
                    lstResultadoTorneo.Items.Add(resultado);
                }
            }
        }


        private void cbAñoTemporadaJugadora_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbJugadoras.SelectedItem is Jugadora jugadora && cmbAñoTemporadaJugadora.SelectedItem is int año)
            {
                lstResultadoTemporada.Items.Clear();
                var partidos = new PartidoDAO().ObtenerPartidosDeJugadoraEnTemporada(jugadora.Id, año);
                foreach (var p in partidos)
                {
                    string rival = (p.Jugadora1.Id == jugadora.Id) ? p.Jugadora2.Nombre : p.Jugadora1.Nombre;
                    string torneo = p.Torneo?.Nombre ?? "¿?";
                    string resultado = $"{torneo} - {p.Ronda} vs {rival} | " +
                                       $"{p.SetsJ1[0]}-{p.SetsJ2[0]}, {p.SetsJ1[1]}-{p.SetsJ2[1]}, {p.SetsJ1[2]}-{p.SetsJ2[2]}";
                    lstResultadoTemporada.Items.Add(resultado);
                }
            }
        }
        // ---------------------- TEMPORADAS ----------------------
        private void cmbAñoTemporada_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAñoTemporada.SelectedItem is int año)
            {
                var temporadaDAO = new TemporadaDAO();
                var clasificacion = temporadaDAO.ObtenerClasificacionPorTemporada(año);

                MessageBox.Show($"Total de jugadoras encontradas: {clasificacion.Count}");


                // Limpiar el DataGridView antes de agregar nuevos datos
                dgvClasificacion.Rows.Clear();

                // Mostrar los resultados en el DataGridView
                foreach (var informe in clasificacion)
                {
                    dgvClasificacion.Rows.Add(informe.Jugadora.Nombre, informe.Puntos, informe.TorneosGanados, informe.FinalesDisputadas);
                }
            }
        }



        // ---------------------- CARGA INICIAL ----------------------

        private void CargarTorneos()
        {
            var torneos = new Torneo().ObtenerTodos();
            cmbTorneos.DataSource = torneos;
            cmbTorneos.DisplayMember = "Nombre";
            cmbTorneos.ValueMember = "Id";

            cmbTorneoJugadora.DataSource = new List<Torneo>(torneos);
            cmbTorneoJugadora.DisplayMember = "Nombre";
            cmbTorneoJugadora.ValueMember = "Id";
        }

        private void CargarJugadoras()
        {
            var jugadoras = Jugadora.LeerTodas();
            cmbJugadoras.DataSource = jugadoras;
            cmbJugadoras.DisplayMember = "Nombre";
            cmbJugadoras.ValueMember = "Id";
        }

        private void CargarAnios()
        {
            var años = new TemporadaDAO().ObtenerTodas().Select(t => t.Año).ToList();
            cmbAñoTemporadaJugadora.DataSource = años;
        }

        private void CargarAñosTemporada()
        {
            var temporadaDAO = new TemporadaDAO();
            var años = temporadaDAO.ObtenerTodosLosAñosTemporada();

            cmbAñoTemporada.DataSource = años;
        }

    }
}
