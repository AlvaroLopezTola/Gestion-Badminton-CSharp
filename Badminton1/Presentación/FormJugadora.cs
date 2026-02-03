using Badminton.Dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Badminton.Presentación
{
    public partial class FormJugadora : Form
    {
        public FormJugadora()
        {
            InitializeComponent();
        }
       


        // BOTON DE LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtID.Text = string.Empty;
            txtNombre.Text = string.Empty;
            dtpFecha.Value = DateTime.Now;
            cmbPais.SelectedIndex = -1;
            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnInsertar.Enabled = true;
        }
        //BOTON DE INSERTAR
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (cmbPais.SelectedIndex == 0) { cmbPais.SelectedIndex = 1; }
            if (txtNombre.Text != string.Empty && cmbPais.SelectedIndex != -1)
            {
                Jugadora jugadora = new Jugadora();
                jugadora.Nombre = txtNombre.Text;
                jugadora.FechaNacimiento = dtpFecha.Value;
                jugadora.Pais = (Pais)cmbPais.SelectedItem;

                try
                {
                    if (jugadora.InsertarJugadora() == 1)
                    {
                        lstJugadoras.Items.Add(jugadora);
                        btnLimpiar.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Error al insertar la jugadora");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al insertar la jugadora: " + ex.Message);
                }
            }
        }
        //BOTON DE ACTUALIZAR
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtID.Text != string.Empty && txtNombre.Text != string.Empty && cmbPais.SelectedIndex != -1)
            {
                Jugadora jugadora = new Jugadora(Convert.ToInt32(txtID.Text));
                jugadora.Nombre = txtNombre.Text;
                jugadora.FechaNacimiento = dtpFecha.Value;
                jugadora.Pais = (Pais)cmbPais.SelectedItem;

                try
                {
                    if (jugadora.ActualizarJugadora() == 1)
                    {
                        lstJugadoras.Items[lstJugadoras.SelectedIndex] = jugadora;
                        btnLimpiar.PerformClick();
                    }
                    else
                    {
                        MessageBox.Show("Error al actualizar la jugadora");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al actualizar la jugadora: " + ex.Message);
                }
            }

        }
        // BOTON DE ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtID.Text != string.Empty)
            {
                Jugadora jugadora = new Jugadora(Convert.ToInt32(txtID.Text));
                if (MessageBox.Show("¿Estás seguro de que quieres eliminar la jugadora?", "Eliminar jugadora", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        Jugadora Jugadora = new Jugadora();
                        if (Jugadora.EliminarJugadora() == 1)
                        {
                            int indice = lstJugadoras.SelectedIndex;
                            lstJugadoras.Items.RemoveAt(indice);
                            btnLimpiar.PerformClick();
                        }
                        else
                        {
                            MessageBox.Show("Error al eliminar la jugadora");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al eliminar la jugadora: " + ex.Message);
                    }
                }

            }
        }
        // LIST BOX 
        
        //  CARGA DE LOS DATOS EN LOS CAMPOS
        private void FormJugadora_Load_1(object sender, EventArgs e)
        {
            Jugadora jAux = new Jugadora();
            List<Jugadora> jugadoras = jAux.LeerTodasJugadoras();
            foreach (Jugadora j in jugadoras)
            {
                lstJugadoras.Items.Add(j);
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

       

        private void lstJugadoras_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstJugadoras.SelectedItem != null)
            {
                Jugadora jugadora = (Jugadora)lstJugadoras.SelectedItem;
                txtID.Text = jugadora.Id.ToString();
                txtNombre.Text = jugadora.Nombre;
                dtpFecha.Value = jugadora.FechaNacimiento;
                cmbPais.Text = jugadora.Pais.ToString();

                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnInsertar.Enabled = false;
            }
        }
    }
}
