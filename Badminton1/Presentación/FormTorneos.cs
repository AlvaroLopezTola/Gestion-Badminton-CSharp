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

namespace Badminton.Presentación
{
    public partial class FormTorneos : Form
    {
        public FormTorneos()
        {
            InitializeComponent();
        }




        private void FormTorneos_Load(object sender, EventArgs e)
        {
            Torneo tAux = new Torneo();
            List<Torneo> torneos = tAux.ObtenerTodosTorneos();
            foreach (Torneo torneo in torneos)
            {
                lstTorneos.Items.Add(torneo);
            }
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;

            Pais pAux = new Pais();
            List<Pais> paises = pAux.ObtenerTodosPaises();
            foreach (Pais pais in paises)
            {
                cmbPais.Items.Add(pais);
            }
            btnActualizar.Enabled = true;
            btnEliminar.Enabled = true;
        }

        // BOTON INSERTAR
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text != string.Empty && txtCiudad.Text != string.Empty && cmbPais.SelectedIndex != -1)
            {
                Torneo torneo = new Torneo();
                torneo.Nombre = txtNombre.Text;
                torneo.Ciudad = txtCiudad.Text;
                torneo.Pais = (Pais)cmbPais.SelectedItem;

                try
                {
                    if (torneo.InsertarTorneo() == 1)
                    {
                        lstTorneos.Items.Add(torneo);
                        MessageBox.Show("Torneo insertado correctamente");
                        btnLimpiar.PerformClick();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al insertar el torneo: " + ex.Message);
                }
            }
        }

        // BOTON ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtID.Text != string.Empty)
            {
                Torneo torneo = new Torneo(Convert.ToInt32(txtID.Text));
                try
                {
                    if (torneo.EliminarTorneo() == 1)
                    {
                        lstTorneos.Items.RemoveAt(lstTorneos.SelectedIndex);
                        MessageBox.Show("Torneo eliminado correctamente");
                        btnLimpiar.PerformClick();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar el torneo: " + ex.Message);
                }
            }
        }

        // BOTON LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            {
                txtID.Text = string.Empty;
                txtNombre.Text = string.Empty;
                txtCiudad.Text = string.Empty;
                cmbPais.SelectedIndex = -1;

                btnActualizar.Enabled = false;
                btnEliminar.Enabled = false;
                btnInsertar.Enabled = true;
            }
        }

        // BOTON ACTUALIZAR
        private void Actualizar_Click(object sender, EventArgs e)
        {
            if (txtID.Text != string.Empty && txtNombre.Text != string.Empty && txtCiudad.Text != string.Empty && cmbPais.SelectedIndex != -1)
            {
                Torneo torneo = new Torneo(Convert.ToInt32(txtID.Text));
                torneo.Nombre = txtNombre.Text;
                torneo.Ciudad = txtCiudad.Text;
                torneo.Pais = (Pais)cmbPais.SelectedItem;

                try
                {
                    if (torneo.ActualizarTorneo() == 1)
                    {
                        int indice = lstTorneos.SelectedIndex;
                        lstTorneos.Items.RemoveAt(indice);
                        lstTorneos.Items.Insert(indice, torneo);
                        MessageBox.Show("Torneo actualizado correctamente");
                        btnLimpiar.PerformClick();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar el torneo: " + ex.Message);
                }
            }
        }

        private void lstTorneos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTorneos.SelectedItem != null)
            {
                Torneo torneo = (Torneo)lstTorneos.SelectedItem;
                txtID.Text = torneo.Id.ToString();
                txtNombre.Text = torneo.Nombre;
                txtCiudad.Text = torneo.Ciudad;
                cmbPais.Text = torneo.Pais.ToString();

                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnInsertar.Enabled = false;
            }
        }

        
    }
}
