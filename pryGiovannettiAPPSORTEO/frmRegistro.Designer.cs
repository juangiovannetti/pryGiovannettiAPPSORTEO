namespace pryGiovannettiAPPSORTEO
{
    partial class FrmRegistro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRegistro));
            lblNombre = new Label();
            txtCantidad = new TextBox();
            btnRegistrar = new Button();
            lblFecha = new Label();
            lblCantidad = new Label();
            txtNombre = new TextBox();
            dtpFecha = new DateTimePicker();
            lstResultado = new ListBox();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(12, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(158, 23);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre Del Sorteo";
            // 
            // txtCantidad
            // 
            txtCantidad.Enabled = false;
            txtCantidad.Location = new Point(235, 144);
            txtCantidad.Margin = new Padding(3, 4, 3, 4);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(114, 27);
            txtCantidad.TabIndex = 1;
            txtCantidad.KeyPress += txtCantidad_KeyPress;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.AppWorkspace;
            btnRegistrar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(207, 213);
            btnRegistrar.Margin = new Padding(3, 4, 3, 4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(142, 47);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFecha.Location = new Point(12, 85);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(140, 23);
            lblFecha.TabIndex = 4;
            lblFecha.Text = "Fecha Del Sorteo";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidad.Location = new Point(12, 144);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(208, 23);
            lblCantidad.TabIndex = 5;
            lblCantidad.Text = "Cantidad De Participantes";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(233, 31);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(116, 27);
            txtNombre.TabIndex = 7;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(233, 82);
            dtpFecha.Margin = new Padding(3, 4, 3, 4);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(116, 27);
            dtpFecha.TabIndex = 8;
            // 
            // lstResultado
            // 
            lstResultado.FormattingEnabled = true;
            lstResultado.Location = new Point(12, 277);
            lstResultado.Name = "lstResultado";
            lstResultado.Size = new Size(319, 104);
            lstResultado.TabIndex = 9;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = SystemColors.AppWorkspace;
            btnCancelar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Location = new Point(50, 213);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(142, 47);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(366, 404);
            Controls.Add(btnCancelar);
            Controls.Add(lstResultado);
            Controls.Add(dtpFecha);
            Controls.Add(txtNombre);
            Controls.Add(lblCantidad);
            Controls.Add(lblFecha);
            Controls.Add(btnRegistrar);
            Controls.Add(txtCantidad);
            Controls.Add(lblNombre);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "APP SORTEO";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtCantidad;
        private Button btnRegistrar;
        private Label lblFecha;
        private Label lblCantidad;
        private TextBox txtNombre;
        private DateTimePicker dtpFecha;
        private ListBox lstResultado;
        private Button btnCancelar;
    }
}
