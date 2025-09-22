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
            numId = new NumericUpDown();
            lblMarca = new Label();
            lblOrigen = new Label();
            lblCantidad = new Label();
            lblPrecio = new Label();
            lblDescripcion = new Label();
            gbCarga = new GroupBox();
            mtxtPrecio = new MaskedTextBox();
            rtbDescripcion = new RichTextBox();
            btnCargar = new Button();
            btnLimpiar = new Button();
            ((System.ComponentModel.ISupportInitialize)numId).BeginInit();
            gbCarga.SuspendLayout();
            SuspendLayout();
            // 
            // cboMarca
            // 
            cboMarca.FormattingEnabled = true;
            cboMarca.Items.AddRange(new object[] { "P", "F", "R" });
            cboMarca.Location = new Point(6, 48);
            cboMarca.Name = "cboMarca";
            cboMarca.Size = new Size(55, 23);
            cboMarca.TabIndex = 0;
            cboMarca.SelectedIndexChanged += cboMarca_SelectedIndexChanged;
            // 
            // cboOrigen
            // 
            cboOrigen.FormattingEnabled = true;
            cboOrigen.Items.AddRange(new object[] { "N", "I" });
            cboOrigen.Location = new Point(97, 47);
            cboOrigen.Name = "cboOrigen";
            cboOrigen.Size = new Size(55, 23);
            cboOrigen.TabIndex = 1;
            cboOrigen.SelectedIndexChanged += cboOrigen_SelectedIndexChanged;
            // 
            // numId
            // 
            numId.Location = new Point(187, 48);
            numId.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numId.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numId.Name = "numId";
            numId.Size = new Size(69, 23);
            numId.TabIndex = 2;
            numId.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(6, 19);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(40, 15);
            lblMarca.TabIndex = 5;
            lblMarca.Text = "Marca";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(97, 19);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(43, 15);
            lblOrigen.TabIndex = 6;
            lblOrigen.Text = "Origen";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(187, 19);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(55, 15);
            lblCantidad.TabIndex = 7;
            lblCantidad.Text = "Cantidad";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(282, 19);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 8;
            lblPrecio.Text = "Precio";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(415, 19);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.RightToLeft = RightToLeft.No;
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 9;
            lblDescripcion.Text = "Descripción";
            // 
            // gbCarga
            // 
            gbCarga.Controls.Add(mtxtPrecio);
            gbCarga.Controls.Add(rtbDescripcion);
            gbCarga.Controls.Add(lblDescripcion);
            gbCarga.Controls.Add(btnCargar);
            gbCarga.Controls.Add(btnLimpiar);
            gbCarga.Controls.Add(cboMarca);
            gbCarga.Controls.Add(lblMarca);
            gbCarga.Controls.Add(lblPrecio);
            gbCarga.Controls.Add(numId);
            gbCarga.Controls.Add(lblCantidad);
            gbCarga.Controls.Add(cboOrigen);
            gbCarga.Controls.Add(lblOrigen);
            gbCarga.Location = new Point(12, 12);
            gbCarga.Name = "gbCarga";
            gbCarga.Size = new Size(733, 156);
            gbCarga.TabIndex = 10;
            gbCarga.TabStop = false;
            gbCarga.Text = "Cargar";
            // 
            // mtxtPrecio
            // 
            mtxtPrecio.Location = new Point(282, 48);
            mtxtPrecio.Mask = "999.99";
            mtxtPrecio.Name = "mtxtPrecio";
            mtxtPrecio.Size = new Size(100, 23);
            mtxtPrecio.TabIndex = 13;
            // 
            // rtbDescripcion
            // 
            rtbDescripcion.Location = new Point(415, 48);
            rtbDescripcion.MaxLength = 50;
            rtbDescripcion.Name = "rtbDescripcion";
            rtbDescripcion.Size = new Size(291, 23);
            rtbDescripcion.TabIndex = 12;
            rtbDescripcion.Text = "";
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(631, 86);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(75, 23);
            btnCargar.TabIndex = 10;
            btnCargar.Text = "Cargar";
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(541, 86);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(75, 23);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // frmRepuestos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(757, 450);
            Controls.Add(gbCarga);
            Name = "frmRepuestos";
            Text = "Repuestos";
            ((System.ComponentModel.ISupportInitialize)numId).EndInit();
            gbCarga.ResumeLayout(false);
            gbCarga.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox cboMarca;
        private ComboBox cboOrigen;
        private NumericUpDown numId;
        private TextBox mtbPrecio;
        private Label lblMarca;
        private Label lblOrigen;
        private Label lblCantidad;
        private Label lblPrecio;
        private Label lblDescripcion;
        private GroupBox gbCarga;
        private Button btnLimpiar;
        private Button btnCargar;
        private RichTextBox rtbDescripcion;
        private MaskedTextBox mtxtPrecio;
    }
}
