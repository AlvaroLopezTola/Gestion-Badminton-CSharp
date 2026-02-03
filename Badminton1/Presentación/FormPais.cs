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
    public partial class FormPais : Form
    {
        public FormPais()
        {
            InitializeComponent();
        }

        private void FormPais_Load(object sender, EventArgs e)
        {
            Pais pAux = new Pais();
            List<Pais> paises = pAux.ObtenerTodosPaises();
            foreach (Pais pais in paises)
            {
                lstPaises.Items.Add(pais);
            }
            btnActualizar.Enabled = false;
        }

        private void lstPaises_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPaises.SelectedItem != null)
            {
                Pais pais = (Pais)lstPaises.SelectedItem;
                txtID.Text = pais.Id;
                txtNombre.Text = pais.Nombre;
                btnActualizar.Enabled = true;
                btnEliminar.Enabled = true;
                btnInsertar.Enabled = false;
            }
        }
        private string ObtenerId(string nombre)
        {
            string idBase = nombre.Substring(0, 2).ToUpper();
            string id = idBase;
            Boolean encontrado = false;
            for (int i = 2; i < nombre.Length && !encontrado; i++)
            {
                id = idBase + nombre.Substring(i, 1).ToUpper();
                Pais pAux = new Pais();
                if (!pAux.ComprobarCodigo(id))
                {
                    encontrado = true;
                }
            }
            return id;
        }

        // BOTON LIMPIAR
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtID.Text = string.Empty;
            txtNombre.Text = string.Empty;

            btnActualizar.Enabled = false;
            btnEliminar.Enabled = false;
            btnInsertar.Enabled = true;
        }

        // BOTON ACTUALIZAR
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtID.Text != string.Empty && txtNombre.Text != string.Empty)
            {
                Pais pais = new Pais(txtID.Text);
                pais.Nombre = txtNombre.Text;
                try
                {
                    if (pais.ModificarPais() == 1)
                    {
                        int indice = lstPaises.SelectedIndex;
                        lstPaises.Items.RemoveAt(indice);
                        lstPaises.Items.Insert(indice, pais);
                        btnLimpiar.PerformClick();
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }
        // BOTON INSERTAR
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            // Capturar el nombre del país ingresado por el usuario
            string nombrePais = txtNombre.Text.Trim();

            // Validar que el campo no esté vacío
            if (string.IsNullOrEmpty(nombrePais))
            {
                MessageBox.Show("Debe ingresar un Nombre para el país.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Generar automáticamente el ID del país
            string idPais = ObtenerId(nombrePais);

            // Crear un nuevo objeto Pais con el ID generado
            Pais nuevoPais = new Pais(idPais, nombrePais);

            try
            {
                // Intentar insertar el país en la BD
                if (nuevoPais.InsertarPais() == 1)
                {
                    lstPaises.Items.Add(nuevoPais); // Agregar el país a la lista
                    MessageBox.Show($"País insertado correctamente con ID: {idPais}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnLimpiar.PerformClick(); // Limpiar formulario
                }
                else
                {
                    MessageBox.Show("No se pudo insertar el país.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar el país: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        // BOTON ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtID.Text != string.Empty)
            {
                Pais pais = new Pais(txtID.Text);
                try
                {
                    if (pais.EliminarPais() == 1)
                    {
                        lstPaises.Items.RemoveAt(lstPaises.SelectedIndex);
                        btnLimpiar.PerformClick();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar el país: " + ex.Message);
                }
            }

        }
        
    }
}
