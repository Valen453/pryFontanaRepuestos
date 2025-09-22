namespace pryFontanaRepuestos
{
    public partial class frmRepuestos : Form
    {
        string[] vecMarca = new string[100];
        string[] vecOrigen = new string[100];
        string[] vecPrecio = new string[100];
        decimal[] vecIdRepuesto = new decimal[100];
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

        private void btnCargar_Click(object sender, EventArgs e)
        {
            cargar = false;
            recorrer = 0;
            while (recorrer <= indice && cargar == false)
            {
                if (indice != 0 && vecIdRepuesto[recorrer] == vecIdRepuesto[indice])
                {
                    MessageBox.Show("Ya se encuentra el Id dentro de los datos");
                }
                else
                {
                    vecMarca[indice] = cboMarca.Text;
                    vecOrigen[indice] = cboOrigen.Text;
                    //vecPrecio[indice] = mtbPrecio.Text;
                    vecIdRepuesto[indice] = numId.Value;
                    vecDescripcion = new string[100];
                    indice++;
                }

                recorrer++;
            }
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


    }
}
