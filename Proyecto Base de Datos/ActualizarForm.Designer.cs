namespace Proyecto_Base_de_Datos
{
    partial class ActualizarForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnACTUALIZAR = new Button();
            panel1 = new Panel();
            buttonAtras = new Button();
            buttonBuscar = new Button();
            lblCodigoProductoB = new Label();
            txtBoxCodigoProductoB = new TextBox();
            lblTitulo = new Label();
            lblTipoServicioProducto = new Label();
            lblProveedor = new Label();
            lblUnidadMedida = new Label();
            txtBoxNombreProducto = new TextBox();
            lblNombreProducto = new Label();
            labelDescripcion = new Label();
            textBoxDescripcion = new TextBox();
            labelCostoUnitario = new Label();
            textBoxCostoUnitario = new TextBox();
            labelDescuento = new Label();
            textBoxDescuento = new TextBox();
            labelImagen = new Label();
            pictureBoxImagen = new PictureBox();
            buttonImagen = new Button();
            labelFecha = new Label();
            dateTimePicker1 = new DateTimePicker();
            labelCategoria = new Label();
            comboBoxUnidadMedida = new ComboBox();
            comboBoxProveedor = new ComboBox();
            comboBoxTipoServicioProducto = new ComboBox();
            comboBoxCategoria = new ComboBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxImagen).BeginInit();
            SuspendLayout();
            // 
            // btnACTUALIZAR
            // 
            btnACTUALIZAR.Location = new Point(483, 409);
            btnACTUALIZAR.Name = "btnACTUALIZAR";
            btnACTUALIZAR.Size = new Size(108, 45);
            btnACTUALIZAR.TabIndex = 44;
            btnACTUALIZAR.Text = "ACTUALIZAR";
            btnACTUALIZAR.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MediumSlateBlue;
            panel1.Controls.Add(buttonAtras);
            panel1.Location = new Point(654, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(160, 442);
            panel1.TabIndex = 38;
            // 
            // buttonAtras
            // 
            buttonAtras.ImeMode = ImeMode.NoControl;
            buttonAtras.Location = new Point(42, 393);
            buttonAtras.Name = "buttonAtras";
            buttonAtras.Size = new Size(94, 29);
            buttonAtras.TabIndex = 20;
            buttonAtras.Text = "Atras";
            buttonAtras.UseVisualStyleBackColor = true;
            buttonAtras.Click += buttonAtras_Click;
            // 
            // buttonBuscar
            // 
            buttonBuscar.Location = new Point(368, 64);
            buttonBuscar.Name = "buttonBuscar";
            buttonBuscar.Size = new Size(112, 29);
            buttonBuscar.TabIndex = 33;
            buttonBuscar.Text = "BUSCAR";
            buttonBuscar.UseVisualStyleBackColor = true;
            // 
            // lblCodigoProductoB
            // 
            lblCodigoProductoB.AutoSize = true;
            lblCodigoProductoB.Location = new Point(54, 67);
            lblCodigoProductoB.Name = "lblCodigoProductoB";
            lblCodigoProductoB.Size = new Size(147, 20);
            lblCodigoProductoB.TabIndex = 32;
            lblCodigoProductoB.Text = "Codigo del Producto";
            // 
            // txtBoxCodigoProductoB
            // 
            txtBoxCodigoProductoB.Location = new Point(216, 64);
            txtBoxCodigoProductoB.Name = "txtBoxCodigoProductoB";
            txtBoxCodigoProductoB.Size = new Size(125, 27);
            txtBoxCodigoProductoB.TabIndex = 31;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.MediumSlateBlue;
            lblTitulo.ImeMode = ImeMode.NoControl;
            lblTitulo.Location = new Point(125, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(319, 37);
            lblTitulo.TabIndex = 30;
            lblTitulo.Text = "ACTUALIZAR REGISTRO";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // lblTipoServicioProducto
            // 
            lblTipoServicioProducto.AutoSize = true;
            lblTipoServicioProducto.Location = new Point(6, 363);
            lblTipoServicioProducto.Name = "lblTipoServicioProducto";
            lblTipoServicioProducto.Size = new Size(205, 20);
            lblTipoServicioProducto.TabIndex = 54;
            lblTipoServicioProducto.Text = "Tipo de Servicio del Producto";
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(6, 321);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(77, 20);
            lblProveedor.TabIndex = 52;
            lblProveedor.Text = "Proveedor";
            // 
            // lblUnidadMedida
            // 
            lblUnidadMedida.AutoSize = true;
            lblUnidadMedida.Location = new Point(6, 287);
            lblUnidadMedida.Name = "lblUnidadMedida";
            lblUnidadMedida.Size = new Size(133, 20);
            lblUnidadMedida.TabIndex = 50;
            lblUnidadMedida.Text = "Unidad de Medida";
            // 
            // txtBoxNombreProducto
            // 
            txtBoxNombreProducto.Location = new Point(223, 101);
            txtBoxNombreProducto.Name = "txtBoxNombreProducto";
            txtBoxNombreProducto.Size = new Size(124, 27);
            txtBoxNombreProducto.TabIndex = 47;
            // 
            // lblNombreProducto
            // 
            lblNombreProducto.AutoSize = true;
            lblNombreProducto.Location = new Point(12, 101);
            lblNombreProducto.Name = "lblNombreProducto";
            lblNombreProducto.Size = new Size(153, 20);
            lblNombreProducto.TabIndex = 46;
            lblNombreProducto.Text = "Nombre del Producto";
            lblNombreProducto.Click += lblNombreProducto_Click;
            // 
            // labelDescripcion
            // 
            labelDescripcion.AutoSize = true;
            labelDescripcion.Location = new Point(12, 134);
            labelDescripcion.Name = "labelDescripcion";
            labelDescripcion.Size = new Size(87, 20);
            labelDescripcion.TabIndex = 55;
            labelDescripcion.Text = "Descripcion";
            labelDescripcion.Click += label1_Click;
            // 
            // textBoxDescripcion
            // 
            textBoxDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxDescripcion.Location = new Point(223, 134);
            textBoxDescripcion.Name = "textBoxDescripcion";
            textBoxDescripcion.Size = new Size(122, 27);
            textBoxDescripcion.TabIndex = 56;
            // 
            // labelCostoUnitario
            // 
            labelCostoUnitario.AutoSize = true;
            labelCostoUnitario.Location = new Point(12, 171);
            labelCostoUnitario.Name = "labelCostoUnitario";
            labelCostoUnitario.Size = new Size(104, 20);
            labelCostoUnitario.TabIndex = 57;
            labelCostoUnitario.Text = "Costo Unitario";
            // 
            // textBoxCostoUnitario
            // 
            textBoxCostoUnitario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxCostoUnitario.Location = new Point(223, 171);
            textBoxCostoUnitario.Name = "textBoxCostoUnitario";
            textBoxCostoUnitario.Size = new Size(122, 27);
            textBoxCostoUnitario.TabIndex = 58;
            // 
            // labelDescuento
            // 
            labelDescuento.AutoSize = true;
            labelDescuento.Location = new Point(12, 207);
            labelDescuento.Name = "labelDescuento";
            labelDescuento.Size = new Size(79, 20);
            labelDescuento.TabIndex = 59;
            labelDescuento.Text = "Descuento";
            // 
            // textBoxDescuento
            // 
            textBoxDescuento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBoxDescuento.Location = new Point(223, 204);
            textBoxDescuento.Name = "textBoxDescuento";
            textBoxDescuento.Size = new Size(122, 27);
            textBoxDescuento.TabIndex = 60;
            // 
            // labelImagen
            // 
            labelImagen.AutoSize = true;
            labelImagen.Location = new Point(443, 111);
            labelImagen.Name = "labelImagen";
            labelImagen.Size = new Size(59, 20);
            labelImagen.TabIndex = 61;
            labelImagen.Text = "Imagen";
            labelImagen.Click += label1_Click_1;
            // 
            // pictureBoxImagen
            // 
            pictureBoxImagen.Location = new Point(443, 138);
            pictureBoxImagen.Name = "pictureBoxImagen";
            pictureBoxImagen.Size = new Size(160, 78);
            pictureBoxImagen.TabIndex = 62;
            pictureBoxImagen.TabStop = false;
            // 
            // buttonImagen
            // 
            buttonImagen.Location = new Point(514, 234);
            buttonImagen.Name = "buttonImagen";
            buttonImagen.Size = new Size(118, 41);
            buttonImagen.TabIndex = 63;
            buttonImagen.Text = "Cargar Imagen";
            buttonImagen.UseVisualStyleBackColor = true;
            // 
            // labelFecha
            // 
            labelFecha.AutoSize = true;
            labelFecha.Location = new Point(6, 248);
            labelFecha.Name = "labelFecha";
            labelFecha.Size = new Size(121, 20);
            labelFecha.TabIndex = 64;
            labelFecha.Text = "Fecha de Ingreso";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(161, 248);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(283, 27);
            dateTimePicker1.TabIndex = 65;
            // 
            // labelCategoria
            // 
            labelCategoria.AutoSize = true;
            labelCategoria.Location = new Point(12, 409);
            labelCategoria.Name = "labelCategoria";
            labelCategoria.Size = new Size(74, 20);
            labelCategoria.TabIndex = 66;
            labelCategoria.Text = "Categoria";
            // 
            // comboBoxUnidadMedida
            // 
            comboBoxUnidadMedida.FormattingEnabled = true;
            comboBoxUnidadMedida.Location = new Point(216, 287);
            comboBoxUnidadMedida.Name = "comboBoxUnidadMedida";
            comboBoxUnidadMedida.Size = new Size(151, 28);
            comboBoxUnidadMedida.TabIndex = 67;
            // 
            // comboBoxProveedor
            // 
            comboBoxProveedor.FormattingEnabled = true;
            comboBoxProveedor.Location = new Point(217, 321);
            comboBoxProveedor.Name = "comboBoxProveedor";
            comboBoxProveedor.Size = new Size(151, 28);
            comboBoxProveedor.TabIndex = 68;
            // 
            // comboBoxTipoServicioProducto
            // 
            comboBoxTipoServicioProducto.FormattingEnabled = true;
            comboBoxTipoServicioProducto.Location = new Point(217, 355);
            comboBoxTipoServicioProducto.Name = "comboBoxTipoServicioProducto";
            comboBoxTipoServicioProducto.Size = new Size(151, 28);
            comboBoxTipoServicioProducto.TabIndex = 69;
            // 
            // comboBoxCategoria
            // 
            comboBoxCategoria.FormattingEnabled = true;
            comboBoxCategoria.Location = new Point(216, 401);
            comboBoxCategoria.Name = "comboBoxCategoria";
            comboBoxCategoria.Size = new Size(151, 28);
            comboBoxCategoria.TabIndex = 70;
            // 
            // ActualizarForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 467);
            Controls.Add(comboBoxCategoria);
            Controls.Add(comboBoxTipoServicioProducto);
            Controls.Add(comboBoxProveedor);
            Controls.Add(comboBoxUnidadMedida);
            Controls.Add(labelCategoria);
            Controls.Add(dateTimePicker1);
            Controls.Add(labelFecha);
            Controls.Add(buttonImagen);
            Controls.Add(pictureBoxImagen);
            Controls.Add(labelImagen);
            Controls.Add(textBoxDescuento);
            Controls.Add(labelDescuento);
            Controls.Add(textBoxCostoUnitario);
            Controls.Add(labelCostoUnitario);
            Controls.Add(textBoxDescripcion);
            Controls.Add(labelDescripcion);
            Controls.Add(lblTipoServicioProducto);
            Controls.Add(lblProveedor);
            Controls.Add(lblUnidadMedida);
            Controls.Add(txtBoxNombreProducto);
            Controls.Add(lblNombreProducto);
            Controls.Add(btnACTUALIZAR);
            Controls.Add(panel1);
            Controls.Add(buttonBuscar);
            Controls.Add(lblCodigoProductoB);
            Controls.Add(txtBoxCodigoProductoB);
            Controls.Add(lblTitulo);
            Name = "ActualizarForm";
            Text = "ActualizarForm";
            Load += ActualizarForm_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxImagen).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnACTUALIZAR;
        private Panel panel1;
        private Button buttonAtras;
        private Button buttonBuscar;
        private Label lblCodigoProductoB;
        private TextBox txtBoxCodigoProductoB;
        private Label lblTitulo;
        private Label lblTipoServicioProducto;
        private TextBox txtBoxTipoServicio;
        private Label lblProveedor;
        private TextBox txtBoxProveedor;
        private Label lblUnidadMedida;
        private TextBox txtBoxNombreProducto;
        private Label lblNombreProducto;
        private Label labelDescripcion;
        private TextBox textBoxDescripcion;
        private Label labelCostoUnitario;
        private TextBox textBoxCostoUnitario;
        private Label labelDescuento;
        private TextBox textBoxDescuento;
        private Label labelImagen;
        private PictureBox pictureBoxImagen;
        private Button buttonImagen;
        private Label labelFecha;
        private DateTimePicker dateTimePicker1;
        private Label labelCategoria;
        private ComboBox comboBoxUnidadMedida;
        private ComboBox comboBoxProveedor;
        private ComboBox comboBoxTipoServicioProducto;
        private ComboBox comboBoxCategoria;
    }
}