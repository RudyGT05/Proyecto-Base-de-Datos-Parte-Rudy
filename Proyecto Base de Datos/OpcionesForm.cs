using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Base_de_Datos
{
    public partial class OpcionesForm : Form
    {
        public OpcionesForm()
        {
            InitializeComponent();
            lblUsuario = new Label();
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsuario.Location = new Point(20, 20);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(100, 23);
            Controls.Add(lblUsuario);

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void OpcionesForm_Load(object sender, EventArgs e)
        {
            string usuario = UsuarioActivo.NombreUsuario;

            // Mostrar usuario en algún label opcional
            lblUsuario.Text = $"Usuario: {usuario}";

            // Primero ocultar todo
            IngresarButton.Visible = false;
            butonActualizar.Visible = false;
            buttonEliminarRegistro.Visible = false;
            BuscarButton.Visible = false;

            // Mostrar botones según rol
            switch (usuario)
            {
                case "admin_inventario":
                    IngresarButton.Visible = true;
                    butonActualizar.Visible = true;
                    buttonEliminarRegistro.Visible = true;
                    BuscarButton.Visible = true;
                    break;

                case "gerente":
                    IngresarButton.Visible = true;
                    butonActualizar.Visible = true;
                    BuscarButton.Visible = true;
                    break;

                case "bodega":
                    IngresarButton.Visible = true;
                    BuscarButton.Visible = true;
                    break;

                case "analista":
                    BuscarButton.Visible = true;
                    break;

                default:
                    MessageBox.Show("Usuario no reconocido, permisos limitados.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;
            }
        }


        private void IngresarButton_Click(object sender, EventArgs e)
        {
            IngresarForm ingresarForm = new IngresarForm();
            ingresarForm.Show();
            this.Hide();

        }

        private void buttonEliminarRegistro_Click(object sender, EventArgs e)
        {
            EliminarForm eliminarForm = new EliminarForm();
            eliminarForm.Show();
            this.Hide();
        }

        private void butonActualizar_Click(object sender, EventArgs e)
        {
            ActualizarForm actualizarForm = new ActualizarForm();
            actualizarForm.Show();
            this.Hide();
        }

        private void BuscarButton_Click(object sender, EventArgs e)
        {
            BuscarForm buscarForm = new BuscarForm();
            buscarForm.Show();
            this.Hide();
        }
    }
}
