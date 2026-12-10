namespace CONTROL_DE_INVENTARIO
{
    partial class frmInventario
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblCodigo = new Label();
            lblCosto = new Label();
            lblProducto = new Label();
            lblExistencia = new Label();
            lblMinimo = new Label();
            lblMovimiento = new Label();
            txtCodigo = new TextBox();
            txtMovimiento = new TextBox();
            txtMinimo = new TextBox();
            txtExistencia = new TextBox();
            txtProducto = new TextBox();
            txtCosto = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            rdbEntrada = new RadioButton();
            rdbSalida = new RadioButton();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevoProducto = new Button();
            btnSalir = new Button();
            lblTituloExcistencia = new Label();
            lblExitenciaActual = new Label();
            lblTituloValor = new Label();
            lblValor = new Label();
            lblExistenciaActual = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(12, 25);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(75, 25);
            lblCodigo.TabIndex = 0;
            lblCodigo.Text = "Código:";
            // 
            // lblCosto
            // 
            lblCosto.AutoSize = true;
            lblCosto.Location = new Point(12, 85);
            lblCosto.Name = "lblCosto";
            lblCosto.Size = new Size(63, 25);
            lblCosto.TabIndex = 1;
            lblCosto.Text = "Costo:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(388, 22);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(89, 25);
            lblProducto.TabIndex = 2;
            lblProducto.Text = "Producto:";
            // 
            // lblExistencia
            // 
            lblExistencia.AutoSize = true;
            lblExistencia.Location = new Point(388, 85);
            lblExistencia.Name = "lblExistencia";
            lblExistencia.Size = new Size(91, 25);
            lblExistencia.TabIndex = 3;
            lblExistencia.Text = "Existencia:";
            // 
            // lblMinimo
            // 
            lblMinimo.AutoSize = true;
            lblMinimo.Location = new Point(697, 85);
            lblMinimo.Name = "lblMinimo";
            lblMinimo.Size = new Size(77, 25);
            lblMinimo.TabIndex = 4;
            lblMinimo.Text = "Mínimo:";
            // 
            // lblMovimiento
            // 
            lblMovimiento.AutoSize = true;
            lblMovimiento.Location = new Point(12, 161);
            lblMovimiento.Name = "lblMovimiento";
            lblMovimiento.Size = new Size(112, 25);
            lblMovimiento.TabIndex = 5;
            lblMovimiento.Text = "Movimiento:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(90, 19);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(227, 31);
            txtCodigo.TabIndex = 6;
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(130, 158);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(150, 31);
            txtMovimiento.TabIndex = 7;
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(780, 82);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(150, 31);
            txtMinimo.TabIndex = 9;
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(485, 79);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(150, 31);
            txtExistencia.TabIndex = 10;
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(485, 25);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(445, 31);
            txtProducto.TabIndex = 11;
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(90, 79);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(227, 31);
            txtCosto.TabIndex = 12;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // rdbEntrada
            // 
            rdbEntrada.AutoSize = true;
            rdbEntrada.Location = new Point(387, 163);
            rdbEntrada.Name = "rdbEntrada";
            rdbEntrada.Size = new Size(97, 29);
            rdbEntrada.TabIndex = 13;
            rdbEntrada.TabStop = true;
            rdbEntrada.Text = "Entrada";
            rdbEntrada.UseVisualStyleBackColor = true;
            // 
            // rdbSalida
            // 
            rdbSalida.AutoSize = true;
            rdbSalida.Location = new Point(516, 163);
            rdbSalida.Name = "rdbSalida";
            rdbSalida.Size = new Size(84, 29);
            rdbSalida.TabIndex = 14;
            rdbSalida.TabStop = true;
            rdbSalida.Text = "Salida";
            rdbSalida.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(48, 298);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(170, 34);
            btnRegistrar.TabIndex = 15;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(276, 298);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(170, 34);
            btnAplicar.TabIndex = 16;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            // 
            // btnNuevoProducto
            // 
            btnNuevoProducto.Location = new Point(516, 298);
            btnNuevoProducto.Name = "btnNuevoProducto";
            btnNuevoProducto.Size = new Size(170, 34);
            btnNuevoProducto.TabIndex = 17;
            btnNuevoProducto.Text = "Nuevo Producto";
            btnNuevoProducto.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(926, 298);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(130, 34);
            btnSalir.TabIndex = 18;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // lblTituloExcistencia
            // 
            lblTituloExcistencia.AutoSize = true;
            lblTituloExcistencia.Location = new Point(21, 226);
            lblTituloExcistencia.Name = "lblTituloExcistencia";
            lblTituloExcistencia.Size = new Size(142, 25);
            lblTituloExcistencia.TabIndex = 19;
            lblTituloExcistencia.Text = "Existencia actual:";
            // 
            // lblExitenciaActual
            // 
            lblExitenciaActual.AutoSize = true;
            lblExitenciaActual.Location = new Point(169, 226);
            lblExitenciaActual.Name = "lblExitenciaActual";
            lblExitenciaActual.Size = new Size(0, 25);
            lblExitenciaActual.TabIndex = 20;
            // 
            // lblTituloValor
            // 
            lblTituloValor.AutoSize = true;
            lblTituloValor.Location = new Point(258, 226);
            lblTituloValor.Name = "lblTituloValor";
            lblTituloValor.Size = new Size(169, 25);
            lblTituloValor.TabIndex = 21;
            lblTituloValor.Text = "Valor del Inventario:";
            // 
            // lblValor
            // 
            lblValor.AutoSize = true;
            lblValor.Location = new Point(433, 226);
            lblValor.Name = "lblValor";
            lblValor.Size = new Size(80, 25);
            lblValor.TabIndex = 22;
            lblValor.Text = "RD$0.00";
            // 
            // lblExistenciaActual
            // 
            lblExistenciaActual.AutoSize = true;
            lblExistenciaActual.Location = new Point(169, 226);
            lblExistenciaActual.Name = "lblExistenciaActual";
            lblExistenciaActual.Size = new Size(22, 25);
            lblExistenciaActual.TabIndex = 23;
            lblExistenciaActual.Text = "0";
            // 
            // frmInventario
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 350);
            Controls.Add(lblExistenciaActual);
            Controls.Add(lblValor);
            Controls.Add(lblTituloValor);
            Controls.Add(lblExitenciaActual);
            Controls.Add(lblTituloExcistencia);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevoProducto);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(rdbSalida);
            Controls.Add(rdbEntrada);
            Controls.Add(txtCosto);
            Controls.Add(txtProducto);
            Controls.Add(txtExistencia);
            Controls.Add(txtMinimo);
            Controls.Add(txtMovimiento);
            Controls.Add(txtCodigo);
            Controls.Add(lblMovimiento);
            Controls.Add(lblMinimo);
            Controls.Add(lblExistencia);
            Controls.Add(lblProducto);
            Controls.Add(lblCosto);
            Controls.Add(lblCodigo);
            Name = "frmInventario";
            Text = "Almacen La Economica - Inventario.";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCodigo;
        private Label lblCosto;
        private Label lblProducto;
        private Label lblExistencia;
        private Label lblMinimo;
        private Label lblMovimiento;
        private TextBox txtCodigo;
        private TextBox txtMovimiento;
        private TextBox txtMinimo;
        private TextBox txtExistencia;
        private TextBox txtProducto;
        private TextBox txtCosto;
        private ErrorProvider errorProvider1;
        private RadioButton rdbSalida;
        private RadioButton rdbEntrada;
        private Label lblValor;
        private Label lblTituloValor;
        private Label lblExitenciaActual;
        private Label lblTituloExcistencia;
        private Button btnSalir;
        private Button btnNuevoProducto;
        private Button btnAplicar;
        private Button btnRegistrar;
        private Label lblExistenciaActual;
    }
}
