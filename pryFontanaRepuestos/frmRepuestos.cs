namespace pryFontanaRepuestos
{
    public partial class frmRepuestos : Form
    {

        struct datoRepuesto{
            public string Marca;
            public string Origen;
            public string Precio;
            public string IdRepuesto;
            public string Descripcion;
        }

        datoRepuesto[] vecRepuesto = new datoRepuesto[100];
        
        int indice = 0;
        int recorrer = 0;
        bool cargar = false;
        public frmRepuestos()
        {
            InitializeComponent();
        }


        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            mtxtPrecio.Text = "";
            cboMarca.SelectedIndex = -1;
            cboOrigen.SelectedIndex = -1;
            txtCodigo.Text = "";
            rtbDescripcion.Text = "";
            cboMarca.Focus();
        }

        private void cboMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            verificar_cargar();
        }

        private void cboOrigen_SelectedIndexChanged(object sender, EventArgs e)
        {
            verificar_cargar();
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
            verificar_cargar();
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
                if (vecRepuesto[recorrer].IdRepuesto == txtCodigo.Text)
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
                vecRepuesto[indice].Marca = cboMarca.Text;
                vecRepuesto[indice].Origen = cboOrigen.Text;
                vecRepuesto[indice].Precio = mtxtPrecio.Text;
                vecRepuesto[indice].IdRepuesto = txtCodigo.Text;
                vecRepuesto[indice].Descripcion = rtbDescripcion.Text;
                indice++;
                mtxtPrecio.Text = "";
                cboMarca.SelectedIndex = -1;
                cboOrigen.SelectedIndex = -1;
                txtCodigo.Text = "";
                rtbDescripcion.Text = "";
                cboMarca.Focus();
            }


        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            recorrer = 0;
            lstMostrar.Items.Clear();
            while (recorrer <= indice)
            {
                if (vecRepuesto[recorrer].Marca == cboMarcaMostrar.Text && rbInternacional.Checked && vecRepuesto[recorrer].Origen == "I (Internacional)")
                {
                    lstMostrar.Items.Add("ID: " + vecRepuesto[recorrer].IdRepuesto + "Precio: " + vecRepuesto[recorrer].Precio + "Descripción: " + vecRepuesto[recorrer].Descripcion);
                }
                if (vecRepuesto[indice].Marca == cboMarcaMostrar.Text && rbNacional.Checked && vecRepuesto[recorrer].Origen == "N (Nacional)")
                {
                    lstMostrar.Items.Add("ID: " + vecRepuesto[recorrer].IdRepuesto + " Precio: " + vecRepuesto[recorrer].Precio + " Descripción: " + vecRepuesto[recorrer].Descripcion);
                }
                recorrer++;
            }
            cboMarcaMostrar.SelectedIndex = -1;

        }

        private void verificar_cargar()
        {
            if (cboMarca.SelectedIndex != -1 && cboOrigen.SelectedIndex != -1 &&
            txtCodigo.Text != "" && mtxtPrecio.TextLength == 6 && rtbDescripcion.Text != "" && mtxtPrecio.Text != "")
            {
                btnCarga.Enabled = true;
            }
            else
            {
                btnCarga.Enabled = false;
            }
        }

        private void verificar_buscar()
        {
            if ((rbInternacional.Checked || rbNacional.Checked) && cboMarcaMostrar.SelectedIndex != -1)
            {
                btnBuscar.Enabled = true;
            }
            else
            {
                btnBuscar.Enabled = false;
            }

        }

        private void mtxtPrecio_TextChanged(object sender, EventArgs e)
        {
            verificar_cargar();
        }

        private void rtbDescripcion_TextChanged(object sender, EventArgs e)
        {
            verificar_cargar();
        }

        private void cboMarcaMostrar_SelectedIndexChanged(object sender, EventArgs e)
        {
            verificar_buscar();
        }

        private void rbNacional_CheckedChanged(object sender, EventArgs e)
        {
            verificar_buscar();
        }

        private void rbInternacional_CheckedChanged(object sender, EventArgs e)
        {
            verificar_buscar();
        }
    }
}
