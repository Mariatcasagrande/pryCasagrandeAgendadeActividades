using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryCasagrandeAgendadeActividades
{
    public partial class frmActividades : Form
    {
        public frmActividades()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validación de campos vacíos
            if (string.IsNullOrWhiteSpace(txtActividad.Text) || string.IsNullOrWhiteSpace(txtObservacion.Text))
            {
                MessageBox.Show("Por favor complete todos los campos antes de agregar.",
                                "Campos incompletos",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return; 
            }
            clsConexion clsConexionBD = new clsConexion();
            clsConexionBD.ConectarBD();
            clsConexionBD.AgregarABase(
                txtActividad.Text,
                Convert.ToDateTime(dtpFecha.Text),
                txtObservacion.Text
            );
        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtActividad.Text = "";
            txtObservacion.Text = "";

        }
    }
}
