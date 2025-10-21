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
            lblNombreSorteo = new Label();
            textBox1 = new TextBox();
            btnRegistrar = new Button();
            lblFechaDelSorteo = new Label();
            lblCantidadPrticipantes = new Label();
            textBox3 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            SuspendLayout();
            // 
            // lblNombreSorteo
            // 
            lblNombreSorteo.AutoSize = true;
            lblNombreSorteo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombreSorteo.Location = new Point(17, 42);
            lblNombreSorteo.Name = "lblNombreSorteo";
            lblNombreSorteo.Size = new Size(166, 23);
            lblNombreSorteo.TabIndex = 0;
            lblNombreSorteo.Text = "Nombre Del Sorteo";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(238, 160);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(114, 27);
            textBox1.TabIndex = 1;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.ActiveCaptionText;
            btnRegistrar.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(222, 233);
            btnRegistrar.Margin = new Padding(3, 4, 3, 4);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(130, 41);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += button1_Click;
            // 
            // lblFechaDelSorteo
            // 
            lblFechaDelSorteo.AutoSize = true;
            lblFechaDelSorteo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFechaDelSorteo.Location = new Point(17, 104);
            lblFechaDelSorteo.Name = "lblFechaDelSorteo";
            lblFechaDelSorteo.Size = new Size(145, 23);
            lblFechaDelSorteo.TabIndex = 4;
            lblFechaDelSorteo.Text = "Fecha Del Sorteo";
            // 
            // lblCantidadPrticipantes
            // 
            lblCantidadPrticipantes.AutoSize = true;
            lblCantidadPrticipantes.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCantidadPrticipantes.Location = new Point(17, 160);
            lblCantidadPrticipantes.Name = "lblCantidadPrticipantes";
            lblCantidadPrticipantes.Size = new Size(197, 23);
            lblCantidadPrticipantes.TabIndex = 5;
            lblCantidadPrticipantes.Text = "Cantidad  Participantes";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(205, 42);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(147, 27);
            textBox3.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(205, 104);
            dateTimePicker1.Margin = new Padding(3, 4, 3, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(147, 27);
            dateTimePicker1.TabIndex = 8;
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 334);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox3);
            Controls.Add(lblCantidadPrticipantes);
            Controls.Add(lblFechaDelSorteo);
            Controls.Add(btnRegistrar);
            Controls.Add(textBox1);
            Controls.Add(lblNombreSorteo);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrmRegistro";
            Text = "APP SORTEO";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreSorteo;
        private TextBox textBox1;
        private Button btnRegistrar;
        private Label lblFechaDelSorteo;
        private Label lblCantidadPrticipantes;
        private TextBox textBox3;
        private DateTimePicker dateTimePicker1;
    }
}
