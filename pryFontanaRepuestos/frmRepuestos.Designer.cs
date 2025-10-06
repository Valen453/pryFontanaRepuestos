namespace pryFontanaRepuestos
{
    partial class frmRepuestos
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
            cboMarca = new ComboBox();
            cboOrigen = new ComboBox();
            lblMarca = new Label();
            lblOrigen = new Label();
            lblCodigo = new Label();
            lblPrecio = new Label();
            lblDescripcion = new Label();
            gbCarga = new GroupBox();
            txtCodigo = new TextBox();
            btnCarga = new Button();
            mtxtPrecio = new MaskedTextBox();
            rtbDescripcion = new RichTextBox();
            btnLimpiar = new Button();
            tbPrincipal = new TabControl();
            tbPagCargar = new TabPage();
            tbPagMostrar = new TabPage();
            gbMostrar = new GroupBox();
            btnBuscar = new Button();
            lstMostrar = new ListBox();
            cboMarcaMostrar = new ComboBox();
            rbNacional = new RadioButton();
            rbInternacional = new RadioButton();
            lblMarcaMostrar = new Label();
            gbCarga.SuspendLayout();
            tbPrincipal.SuspendLayout();
            tbPagCargar.SuspendLayout();
            tbPagMostrar.SuspendLayout();
            gbMostrar.SuspendLayout();
            SuspendLayout();
            // 
            // cboMarca
            // 
            cboMarca.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMarca.FormattingEnabled = true;
            cboMarca.Location = new Point(12, 46);
            cboMarca.Name = "cboMarca";
            cboMarca.Size = new Size(111, 23);
            cboMarca.TabIndex = 0;
            cboMarca.SelectedIndexChanged += cboMarca_SelectedIndexChanged;
            // 
            // cboOrigen
            // 
            cboOrigen.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrigen.FormattingEnabled = true;
            cboOrigen.Location = new Point(168, 47);
            cboOrigen.Name = "cboOrigen";
            cboOrigen.Size = new Size(136, 23);
            cboOrigen.TabIndex = 1;
            cboOrigen.SelectedIndexChanged += cboOrigen_SelectedIndexChanged;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(12, 19);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(40, 15);
            lblMarca.TabIndex = 5;
            lblMarca.Text = "Marca";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(168, 19);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(43, 15);
            lblOrigen.TabIndex = 6;
            lblOrigen.Text = "Origen";
            // 
            // lblCodigo
            // 
            lblCodigo.AutoSize = true;
            lblCodigo.Location = new Point(12, 104);
            lblCodigo.Name = "lblCodigo";
            lblCodigo.Size = new Size(46, 15);
            lblCodigo.TabIndex = 7;
            lblCodigo.Text = "Código";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(168, 104);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 8;
            lblPrecio.Text = "Precio";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(13, 188);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.RightToLeft = RightToLeft.No;
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 9;
            lblDescripcion.Text = "Descripción";
            // 
            // gbCarga
            // 
            gbCarga.Controls.Add(txtCodigo);
            gbCarga.Controls.Add(btnCarga);
            gbCarga.Controls.Add(mtxtPrecio);
            gbCarga.Controls.Add(rtbDescripcion);
            gbCarga.Controls.Add(lblDescripcion);
            gbCarga.Controls.Add(btnLimpiar);
            gbCarga.Controls.Add(cboMarca);
            gbCarga.Controls.Add(lblMarca);
            gbCarga.Controls.Add(lblPrecio);
            gbCarga.Controls.Add(lblCodigo);
            gbCarga.Controls.Add(cboOrigen);
            gbCarga.Controls.Add(lblOrigen);
            gbCarga.Location = new Point(18, 18);
            gbCarga.Name = "gbCarga";
            gbCarga.Size = new Size(326, 350);
            gbCarga.TabIndex = 10;
            gbCarga.TabStop = false;
            gbCarga.Text = "Cargar";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(13, 133);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 15;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            txtCodigo.KeyPress += txtCodigo_KeyPress;
            // 
            // btnCarga
            // 
            btnCarga.Enabled = false;
            btnCarga.Location = new Point(148, 310);
            btnCarga.Name = "btnCarga";
            btnCarga.Size = new Size(75, 23);
            btnCarga.TabIndex = 14;
            btnCarga.Text = "Cargar";
            btnCarga.UseVisualStyleBackColor = true;
            btnCarga.Click += btnCarga_Click;
            // 
            // mtxtPrecio
            // 
            mtxtPrecio.Location = new Point(168, 133);
            mtxtPrecio.Mask = "999.99";
            mtxtPrecio.Name = "mtxtPrecio";
            mtxtPrecio.Size = new Size(136, 23);
            mtxtPrecio.TabIndex = 13;
            mtxtPrecio.TextChanged += mtxtPrecio_TextChanged;
            // 
            // rtbDescripcion
            // 
            rtbDescripcion.Location = new Point(13, 206);
            rtbDescripcion.MaxLength = 50;
            rtbDescripcion.Name = "rtbDescripcion";
            rtbDescripcion.Size = new Size(291, 98);
            rtbDescripcion.TabIndex = 12;
            rtbDescripcion.Text = "";
            rtbDescripcion.TextChanged += rtbDescripcion_TextChanged;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(229, 310);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // tbPrincipal
            // 
            tbPrincipal.Controls.Add(tbPagCargar);
            tbPrincipal.Controls.Add(tbPagMostrar);
            tbPrincipal.Location = new Point(22, 12);
            tbPrincipal.Name = "tbPrincipal";
            tbPrincipal.SelectedIndex = 0;
            tbPrincipal.Size = new Size(374, 426);
            tbPrincipal.TabIndex = 11;
            // 
            // tbPagCargar
            // 
            tbPagCargar.Controls.Add(gbCarga);
            tbPagCargar.Location = new Point(4, 24);
            tbPagCargar.Name = "tbPagCargar";
            tbPagCargar.Padding = new Padding(3);
            tbPagCargar.Size = new Size(366, 398);
            tbPagCargar.TabIndex = 0;
            tbPagCargar.Text = "Cargar";
            tbPagCargar.UseVisualStyleBackColor = true;
            // 
            // tbPagMostrar
            // 
            tbPagMostrar.Controls.Add(gbMostrar);
            tbPagMostrar.Location = new Point(4, 24);
            tbPagMostrar.Name = "tbPagMostrar";
            tbPagMostrar.Padding = new Padding(3);
            tbPagMostrar.Size = new Size(366, 398);
            tbPagMostrar.TabIndex = 1;
            tbPagMostrar.Text = "Mostrar";
            tbPagMostrar.UseVisualStyleBackColor = true;
            // 
            // gbMostrar
            // 
            gbMostrar.Controls.Add(btnBuscar);
            gbMostrar.Controls.Add(lstMostrar);
            gbMostrar.Controls.Add(cboMarcaMostrar);
            gbMostrar.Controls.Add(rbNacional);
            gbMostrar.Controls.Add(rbInternacional);
            gbMostrar.Controls.Add(lblMarcaMostrar);
            gbMostrar.Location = new Point(6, 6);
            gbMostrar.Name = "gbMostrar";
            gbMostrar.Size = new Size(342, 375);
            gbMostrar.TabIndex = 9;
            gbMostrar.TabStop = false;
            gbMostrar.Text = "Mostrar";
            // 
            // btnBuscar
            // 
            btnBuscar.Enabled = false;
            btnBuscar.Location = new Point(234, 335);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 0;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // lstMostrar
            // 
            lstMostrar.FormattingEnabled = true;
            lstMostrar.ItemHeight = 15;
            lstMostrar.Location = new Point(35, 154);
            lstMostrar.Name = "lstMostrar";
            lstMostrar.Size = new Size(274, 154);
            lstMostrar.TabIndex = 8;
            // 
            // cboMarcaMostrar
            // 
            cboMarcaMostrar.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMarcaMostrar.FormattingEnabled = true;
            cboMarcaMostrar.Location = new Point(35, 48);
            cboMarcaMostrar.Name = "cboMarcaMostrar";
            cboMarcaMostrar.Size = new Size(121, 23);
            cboMarcaMostrar.TabIndex = 0;
            cboMarcaMostrar.SelectedIndexChanged += cboMarcaMostrar_SelectedIndexChanged;
            // 
            // rbNacional
            // 
            rbNacional.AutoSize = true;
            rbNacional.Location = new Point(35, 103);
            rbNacional.Name = "rbNacional";
            rbNacional.Size = new Size(72, 19);
            rbNacional.TabIndex = 3;
            rbNacional.TabStop = true;
            rbNacional.Text = "Nacional";
            rbNacional.UseVisualStyleBackColor = true;
            rbNacional.CheckedChanged += rbNacional_CheckedChanged;
            // 
            // rbInternacional
            // 
            rbInternacional.AutoSize = true;
            rbInternacional.Location = new Point(228, 103);
            rbInternacional.Name = "rbInternacional";
            rbInternacional.Size = new Size(81, 19);
            rbInternacional.TabIndex = 4;
            rbInternacional.TabStop = true;
            rbInternacional.Text = "Importado";
            rbInternacional.UseVisualStyleBackColor = true;
            rbInternacional.CheckedChanged += rbInternacional_CheckedChanged;
            // 
            // lblMarcaMostrar
            // 
            lblMarcaMostrar.AutoSize = true;
            lblMarcaMostrar.Location = new Point(35, 30);
            lblMarcaMostrar.Name = "lblMarcaMostrar";
            lblMarcaMostrar.Size = new Size(40, 15);
            lblMarcaMostrar.TabIndex = 5;
            lblMarcaMostrar.Text = "Marca";
            // 
            // frmRepuestos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(413, 450);
            Controls.Add(tbPrincipal);
            Name = "frmRepuestos";
            Text = "Repuestos";
            Load += frmRepuestos_Load;
            gbCarga.ResumeLayout(false);
            gbCarga.PerformLayout();
            tbPrincipal.ResumeLayout(false);
            tbPagCargar.ResumeLayout(false);
            tbPagMostrar.ResumeLayout(false);
            gbMostrar.ResumeLayout(false);
            gbMostrar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboMarca;
        private ComboBox cboOrigen;
        private NumericUpDown numId;
        private TextBox mtbPrecio;
        private Label lblMarca;
        private Label lblOrigen;
        private Label lblCodigo;
        private Label lblPrecio;
        private Label lblDescripcion;
        private GroupBox gbCarga;
        private Button btnLimpiar;
        private RichTextBox rtbDescripcion;
        private MaskedTextBox mtxtPrecio;
        private TabControl tbPrincipal;
        private TabPage tbPagCargar;
        private TabPage tbPagMostrar;
        private ComboBox cboMarcaMostrar;
        private GroupBox gbMostrar;
        private ListBox lstMostrar;
        private RadioButton rbNacional;
        private RadioButton rbInternacional;
        private Label lblMarcaMostrar;
        private Button btnBuscar;
        private Button btnCarga;
        private TextBox txtCodigo;
    }
}
