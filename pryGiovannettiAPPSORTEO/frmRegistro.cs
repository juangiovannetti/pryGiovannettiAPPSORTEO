using static System.Runtime.InteropServices.JavaScript.JSType;

namespace pryGiovannettiAPPSORTEO
{
    public partial class FrmRegistro : Form
    {
        public FrmRegistro()
        {
            InitializeComponent();
        }
        //definición de variables
        string Nombre = "";
        int Cantidad = 0;

        struct datosSorteo
        {

            public string Nombre;
            public int Cantidad;

        }

        datosSorteo[] vecSorteos = new datosSorteo[5];
        int indice = 0;

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            //Validamos que el array no este lleno
            if (indice >= vecSorteos.Length)
            {
                MessageBox.Show("El array se encuentra lleno, no se puede grabar más datos.", "Array lleno",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnRegistrar.Enabled = false;
            }

            vecSorteos[indice].Nombre = txtNombre.Text;
            vecSorteos[indice].Cantidad = Convert.ToInt32(txtCantidad.Text);
            Nombre = txtNombre.Text;
            Cantidad = Convert.ToInt32(txtCantidad.Text);

            //Muestro resultados
            lstResultado.Items.Add("Nombre Sorteo:" + vecSorteos[indice].Nombre +
                "|Total Participantes:" + vecSorteos[indice].Cantidad);
            indice++;
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text != "")
            {
                txtCantidad.Enabled = true;
            }
            else
                txtCantidad.Enabled = false;
        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtCantidad.Text = "";
            txtNombre.Text = "";
        }
    }
}



