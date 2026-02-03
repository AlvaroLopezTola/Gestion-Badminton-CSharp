using Badminton.Dominio.Badminton.Dominio;
using Badminton.Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Badminton.Presentación;

namespace Badminton.Presentación
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void btnPais_Click(object sender, EventArgs e)
        {
            FormPais formPais = new FormPais();

            formPais.ShowDialog();
        }

        private void btnJugadora_Click(object sender, EventArgs e)
        {
            FormJugadora formJugadora = new FormJugadora();

            formJugadora.ShowDialog();
        }

        private void btnTorneo_Click(object sender, EventArgs e)
        {

            FormTorneos formTorneos = new FormTorneos();

            formTorneos.ShowDialog();
        }




        private void btnEdicion_Click(object sender, EventArgs e)
        {
            FormTemporadas formTemporada = new FormTemporadas();
            formTemporada.ShowDialog();
        }

        private void btnInformes_Click(object sender, EventArgs e)
        {
            FormInformes formInformes = new FormInformes();
            formInformes.ShowDialog();
        }
    }
}

