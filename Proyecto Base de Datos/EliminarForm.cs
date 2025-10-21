using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace Proyecto_Base_de_Datos
{
    public partial class EliminarForm : Form
    {
        private string connectionString = "Data Source=192.168.116.129\\MYISTANCE;Initial Catalog=Db_EmpresaDev;User ID=admin_inventario;Password=Adm!n2025$;Encrypt=True;TrustServerCertificate=True;";

        public EliminarForm()
        {
            InitializeComponent();
        }

        private void EliminarForm_Load(object sender, EventArgs e)
        {
            // Opcional: cargar listado inicial en PanelListado
        }

        // 🔹 Botón Buscar
        private void buttonBuscar_Click(object sender, EventArgs e)
        {
            string codigo = txtBoxCodigoProductoBusqueda.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("Ingrese un código de producto para buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                SELECT Producto_Codigo, Producto_Nombre, Proveedor_Id, ServicioBien_Id
                FROM Invt.Tb_Productos 
                WHERE Producto_Codigo = @Codigo";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Codigo", codigo);
                        connection.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtBoxCodigoProducto.Text = reader["Producto_Codigo"].ToString();
                                txtBoxNombreProducto.Text = reader["Producto_Nombre"].ToString();
                                txtBoxProveedor.Text = reader["Proveedor_Id"].ToString();
                                txtBoxTipoServicio.Text = reader["ServicioBien_Id"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Producto no encontrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LimpiarCampos();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar el producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // 🔹 Botón Eliminar
        private void button1_Click(object sender, EventArgs e)
        {
            string codigo = txtBoxCodigoProducto.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                MessageBox.Show("No hay producto seleccionado para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM Invt.Tb_Productos WHERE Producto_Codigo = @Codigo";
                        using (SqlCommand cmd = new SqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@Codigo", codigo);
                            connection.Open();
                            int filas = cmd.ExecuteNonQuery();
                            if (filas > 0)
                            {
                                MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LimpiarCampos();
                            }
                            else
                            {
                                MessageBox.Show("Producto no encontrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void buttonAtras_Click(object sender, EventArgs e)
        {
            OpcionesForm opcionesForm = new OpcionesForm();
            opcionesForm.Show();
            this.Hide();
        }

        private void LimpiarCampos()
        {
            txtBoxCodigoProductoBusqueda.Clear();
            txtBoxCodigoProducto.Clear();
            txtBoxNombreProducto.Clear();
            txtBoxProveedor.Clear();
            txtBoxTipoServicio.Clear();
        }

        private void lblopciones_Click(object sender, EventArgs e)
        {
            // Acción opcional si se hace click en el título
        }
    }
}
