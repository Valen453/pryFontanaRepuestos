namespace pryFontanaRepuestos
{
    public partial class frmRepuestos : Form
    {
        string[] vecMarca = new string[100];
        string[] vecOrigen = new string[100];
        string[] vecPrecio = new string[100];
        string[] vecIdRepuesto = new string[100];
        string[] vecDescripcion = new string[100];
        int indice = 0;
        int recorrer = 0;
        bool cargar = false;
        public frmRepuestos()
        {
            InitializeComponent();
        }


        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void cboMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMarca.SelectedIndex != -1)
            {
                cboOrigen.Enabled = true;
            }
            else
            {
                cboOrigen.Enabled = false;
            }
        }

        private void cboOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmRepuestos_Load(object sender, EventArgs e)
        {
            cboMarca.Items.Add("P (Peugeot)");
            cboMarca.Items.Add("F (Fiat)");
            cboMarca.Items.Add("R (Renault)");
            cboOrigen.Items.Add("N (Nacional)");
            cboOrigen.Items.Add("I (Internacional)");
            cboMarcaMostrar.Items.Add("P (Peugeot)");
            cboMarcaMostrar.Items.Add("F (Fiat)");
            cboMarcaMostrar.Items.Add("R (Renault)");
        }


        private void txtNumero_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite que solo los números se escriban en el TextBox
            if (!char.IsNumber(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {

                e.Handled = true; // Cancela la pulsación de la tecla si no es un número o la tecla Backspace
            }
        }

        private void btnCarga_Click(object sender, EventArgs e)
        {
            cargar = true;
            recorrer = 0;
            while (recorrer <= indice && cargar == true)
            {
                if (vecIdRepuesto[recorrer] == txtCodigo.Text)
                {
                    MessageBox.Show("Ya se encuentra el Id dentro de los datos");
                    cargar = false;
                }
                else
                {
                    recorrer++;
                }

            }
            if (cargar)
            {
                vecMarca[indice] = cboMarca.Text;
                vecOrigen[indice] = cboOrigen.Text;
                vecPrecio[indice] = mtxtPrecio.Text;
                vecIdRepuesto[indice] = txtCodigo.Text;
                vecDescripcion[indice] = rtbDescripcion.Text;
                indice++;
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            recorrer = 0;
            lstMostrar.Items.Clear();
            while (recorrer <= indice)
            {
                if (vecMarca[recorrer] == cboMarcaMostrar.Text && rbInternacional.Checked && vecOrigen[recorrer] == "I (Internacional)")
                {
                        lstMostrar.Items.Add(vecPrecio[recorrer] + vecIdRepuesto[recorrer] + vecDescripcion[indice] + "\n");
                }
                if (vecMarca[recorrer] == cboMarcaMostrar.Text && rbNacional.Checked && vecOrigen[recorrer] == "N (Nacional)")
                {
                    lstMostrar.Items.Add(vecPrecio[recorrer] + vecIdRepuesto[recorrer] + vecDescripcion[indice] + "\n");
                }
                recorrer++;
            }
        }
    }
}
