namespace pryGiovannettiAPPSORTEO
{
    partial class Form1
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
            lblNombreSorteo.Location = new Point(72, 84);
            lblNombreSorteo.Name = "lblNombreSorteo";
            lblNombreSorteo.Size = new Size(106, 15);
            lblNombreSorteo.TabIndex = 0;
            lblNombreSorteo.Text = "Nombre del sorteo";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(222, 206);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(100, 23);
            textBox1.TabIndex = 1;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.AppWorkspace;
            btnRegistrar.Location = new Point(298, 269);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(124, 35);
            btnRegistrar.TabIndex = 3;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += button1_Click;
            // 
            // lblFechaDelSorteo
            // 
            lblFechaDelSorteo.AutoSize = true;
            lblFechaDelSorteo.Location = new Point(72, 144);
            lblFechaDelSorteo.Name = "lblFechaDelSorteo";
            lblFechaDelSorteo.Size = new Size(93, 15);
            lblFechaDelSorteo.TabIndex = 4;
            lblFechaDelSorteo.Text = "Fecha del sorteo";
            // 
            // lblCantidadPrticipantes
            // 
            lblCantidadPrticipantes.AutoSize = true;
            lblCantidadPrticipantes.Location = new Point(72, 206);
            lblCantidadPrticipantes.Name = "lblCantidadPrticipantes";
            lblCantidadPrticipantes.Size = new Size(142, 15);
            lblCantidadPrticipantes.TabIndex = 5;
            lblCantidadPrticipantes.Text = "Cantidad de participantes";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(222, 84);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(200, 23);
            textBox3.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(222, 144);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 8;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox3);
            Controls.Add(lblCantidadPrticipantes);
            Controls.Add(lblFechaDelSorteo);
            Controls.Add(btnRegistrar);
            Controls.Add(textBox1);
            Controls.Add(lblNombreSorteo);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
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
