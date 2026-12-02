namespace AviGestion_.Interfaz
{
    partial class FormClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tlpSuperior = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtBusquedaFiltrado = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAgregarCliente = new System.Windows.Forms.Button();
            this.pnlGrilla = new System.Windows.Forms.Panel();
            this.dgvTablaClientes = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmpresa = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefono = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCorreo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDniCuil = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDireccion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblAyuda = new System.Windows.Forms.Label();
            this.grbRegistrarModificar = new System.Windows.Forms.GroupBox();
            this.tlpCampos = new System.Windows.Forms.TableLayoutPanel();
            this.lblNombreNegocio = new System.Windows.Forms.Label();
            this.lblResponsable = new System.Windows.Forms.Label();
            this.txtNombreNegocio = new System.Windows.Forms.TextBox();
            this.txtResponsable = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblDniCuil = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtDniCuil = new System.Windows.Forms.TextBox();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.lblRegistrarModificar = new System.Windows.Forms.Label();
            this.tlpBotones = new System.Windows.Forms.TableLayoutPanel();
            this.btnVerHistorial = new System.Windows.Forms.Button();
            this.lblEtiqueta = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.tlpSuperior.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlGrilla.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablaClientes)).BeginInit();
            this.grbRegistrarModificar.SuspendLayout();
            this.tlpCampos.SuspendLayout();
            this.tlpBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpSuperior
            // 
            this.tlpSuperior.BackColor = System.Drawing.Color.Beige;
            this.tlpSuperior.ColumnCount = 2;
            this.tlpSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSuperior.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 281F));
            this.tlpSuperior.Controls.Add(this.panel1, 0, 0);
            this.tlpSuperior.Controls.Add(this.btnAgregarCliente, 1, 0);
            this.tlpSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSuperior.Location = new System.Drawing.Point(0, 0);
            this.tlpSuperior.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tlpSuperior.Name = "tlpSuperior";
            this.tlpSuperior.Padding = new System.Windows.Forms.Padding(9, 5, 9, 5);
            this.tlpSuperior.RowCount = 1;
            this.tlpSuperior.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSuperior.Size = new System.Drawing.Size(1326, 85);
            this.tlpSuperior.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(220)))));
            this.panel1.Controls.Add(this.txtBusquedaFiltrado);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(13, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(0, 19, 14, 0);
            this.panel1.Size = new System.Drawing.Size(1019, 65);
            this.panel1.TabIndex = 0;
            // 
            // txtBusquedaFiltrado
            // 
            this.txtBusquedaFiltrado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBusquedaFiltrado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBusquedaFiltrado.Location = new System.Drawing.Point(56, 19);
            this.txtBusquedaFiltrado.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtBusquedaFiltrado.Name = "txtBusquedaFiltrado";
            this.txtBusquedaFiltrado.Size = new System.Drawing.Size(949, 26);
            this.txtBusquedaFiltrado.TabIndex = 1;
            this.txtBusquedaFiltrado.TextChanged += new System.EventHandler(this.txtBusquedaFiltrado_TextChanged);
            this.txtBusquedaFiltrado.Enter += new System.EventHandler(this.txtBusquedaFiltrado_Enter);
            this.txtBusquedaFiltrado.Leave += new System.EventHandler(this.txtBusquedaFiltrado_Leave);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Dock = System.Windows.Forms.DockStyle.Left;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.label1.Location = new System.Drawing.Point(0, 19);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 46);
            this.label1.TabIndex = 2;
            this.label1.Text = "🔍 ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnAgregarCliente
            // 
            this.btnAgregarCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.btnAgregarCliente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarCliente.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAgregarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarCliente.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarCliente.ForeColor = System.Drawing.Color.White;
            this.btnAgregarCliente.Location = new System.Drawing.Point(1040, 10);
            this.btnAgregarCliente.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnAgregarCliente.Name = "btnAgregarCliente";
            this.btnAgregarCliente.Size = new System.Drawing.Size(273, 65);
            this.btnAgregarCliente.TabIndex = 10;
            this.btnAgregarCliente.Text = "+ Agregar Cliente";
            this.btnAgregarCliente.UseVisualStyleBackColor = false;
            this.btnAgregarCliente.Click += new System.EventHandler(this.btnAgregarCliente_Click);
            // 
            // pnlGrilla
            // 
            this.pnlGrilla.BackColor = System.Drawing.Color.Beige;
            this.pnlGrilla.Controls.Add(this.dgvTablaClientes);
            this.pnlGrilla.Controls.Add(this.lblAyuda);
            this.pnlGrilla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrilla.Location = new System.Drawing.Point(0, 85);
            this.pnlGrilla.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlGrilla.Name = "pnlGrilla";
            this.pnlGrilla.Padding = new System.Windows.Forms.Padding(14, 5, 14, 5);
            this.pnlGrilla.Size = new System.Drawing.Size(1326, 270);
            this.pnlGrilla.TabIndex = 2;
            // 
            // dgvTablaClientes
            // 
            this.dgvTablaClientes.AllowUserToAddRows = false;
            this.dgvTablaClientes.AllowUserToDeleteRows = false;
            this.dgvTablaClientes.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvTablaClientes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTablaClientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTablaClientes.BackgroundColor = System.Drawing.Color.White;
            this.dgvTablaClientes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTablaClientes.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTablaClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTablaClientes.ColumnHeadersHeight = 26;
            this.dgvTablaClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTablaClientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNombre,
            this.colApellido,
            this.colEmpresa,
            this.colTelefono,
            this.colCorreo,
            this.colDniCuil,
            this.colDireccion});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTablaClientes.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTablaClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTablaClientes.EnableHeadersVisualStyles = false;
            this.dgvTablaClientes.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvTablaClientes.Location = new System.Drawing.Point(14, 5);
            this.dgvTablaClientes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvTablaClientes.MultiSelect = false;
            this.dgvTablaClientes.Name = "dgvTablaClientes";
            this.dgvTablaClientes.ReadOnly = true;
            this.dgvTablaClientes.RowHeadersVisible = false;
            this.dgvTablaClientes.RowHeadersWidth = 51;
            this.dgvTablaClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTablaClientes.Size = new System.Drawing.Size(1298, 236);
            this.dgvTablaClientes.TabIndex = 3;
            this.dgvTablaClientes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTablaClientes_CellDoubleClick);
            // 
            // colId
            // 
            this.colId.HeaderText = "Id";
            this.colId.MinimumWidth = 6;
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.colId.Visible = false;
            // 
            // colNombre
            // 
            this.colNombre.FillWeight = 85.88832F;
            this.colNombre.HeaderText = "Nombre";
            this.colNombre.MinimumWidth = 6;
            this.colNombre.Name = "colNombre";
            this.colNombre.ReadOnly = true;
            // 
            // colApellido
            // 
            this.colApellido.HeaderText = "Apellido";
            this.colApellido.MinimumWidth = 6;
            this.colApellido.Name = "colApellido";
            this.colApellido.ReadOnly = true;
            // 
            // colEmpresa
            // 
            this.colEmpresa.FillWeight = 85.88832F;
            this.colEmpresa.HeaderText = "Empresa";
            this.colEmpresa.MinimumWidth = 6;
            this.colEmpresa.Name = "colEmpresa";
            this.colEmpresa.ReadOnly = true;
            // 
            // colTelefono
            // 
            this.colTelefono.FillWeight = 85.88832F;
            this.colTelefono.HeaderText = "Teléfono";
            this.colTelefono.MinimumWidth = 6;
            this.colTelefono.Name = "colTelefono";
            this.colTelefono.ReadOnly = true;
            // 
            // colCorreo
            // 
            this.colCorreo.FillWeight = 85.88832F;
            this.colCorreo.HeaderText = "Correo electronico";
            this.colCorreo.MinimumWidth = 6;
            this.colCorreo.Name = "colCorreo";
            this.colCorreo.ReadOnly = true;
            // 
            // colDniCuil
            // 
            this.colDniCuil.FillWeight = 85.88832F;
            this.colDniCuil.HeaderText = "DNI/CUIL";
            this.colDniCuil.MinimumWidth = 6;
            this.colDniCuil.Name = "colDniCuil";
            this.colDniCuil.ReadOnly = true;
            // 
            // colDireccion
            // 
            this.colDireccion.HeaderText = "Direccion";
            this.colDireccion.MinimumWidth = 6;
            this.colDireccion.Name = "colDireccion";
            this.colDireccion.ReadOnly = true;
            // 
            // lblAyuda
            // 
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblAyuda.Location = new System.Drawing.Point(14, 241);
            this.lblAyuda.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Padding = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.lblAyuda.Size = new System.Drawing.Size(51, 24);
            this.lblAyuda.TabIndex = 4;
            this.lblAyuda.Text = "label2";
            // 
            // grbRegistrarModificar
            // 
            this.grbRegistrarModificar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(240)))), ((int)(((byte)(220)))));
            this.grbRegistrarModificar.Controls.Add(this.tlpCampos);
            this.grbRegistrarModificar.Controls.Add(this.lblRegistrarModificar);
            this.grbRegistrarModificar.Controls.Add(this.tlpBotones);
            this.grbRegistrarModificar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grbRegistrarModificar.Location = new System.Drawing.Point(0, 355);
            this.grbRegistrarModificar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.grbRegistrarModificar.Name = "grbRegistrarModificar";
            this.grbRegistrarModificar.Padding = new System.Windows.Forms.Padding(9, 5, 9, 8);
            this.grbRegistrarModificar.Size = new System.Drawing.Size(1326, 431);
            this.grbRegistrarModificar.TabIndex = 1;
            this.grbRegistrarModificar.TabStop = false;
            this.grbRegistrarModificar.Text = "Modificacion";
            // 
            // tlpCampos
            // 
            this.tlpCampos.ColumnCount = 2;
            this.tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCampos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCampos.Controls.Add(this.lblNombreNegocio, 0, 0);
            this.tlpCampos.Controls.Add(this.lblResponsable, 1, 0);
            this.tlpCampos.Controls.Add(this.txtNombreNegocio, 0, 1);
            this.tlpCampos.Controls.Add(this.txtResponsable, 1, 1);
            this.tlpCampos.Controls.Add(this.lblTelefono, 0, 2);
            this.tlpCampos.Controls.Add(this.lblDniCuil, 1, 2);
            this.tlpCampos.Controls.Add(this.txtTelefono, 0, 3);
            this.tlpCampos.Controls.Add(this.txtDniCuil, 1, 3);
            this.tlpCampos.Controls.Add(this.lblCorreo, 0, 4);
            this.tlpCampos.Controls.Add(this.lblDireccion, 1, 4);
            this.tlpCampos.Controls.Add(this.txtEmail, 0, 5);
            this.tlpCampos.Controls.Add(this.txtDireccion, 1, 5);
            this.tlpCampos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCampos.Location = new System.Drawing.Point(9, 66);
            this.tlpCampos.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tlpCampos.Name = "tlpCampos";
            this.tlpCampos.Padding = new System.Windows.Forms.Padding(45, 5, 45, 0);
            this.tlpCampos.RowCount = 6;
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpCampos.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tlpCampos.Size = new System.Drawing.Size(1308, 282);
            this.tlpCampos.TabIndex = 1;
            // 
            // lblNombreNegocio
            // 
            this.lblNombreNegocio.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblNombreNegocio.AutoSize = true;
            this.lblNombreNegocio.BackColor = System.Drawing.Color.Transparent;
            this.lblNombreNegocio.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNombreNegocio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.lblNombreNegocio.Location = new System.Drawing.Point(48, 15);
            this.lblNombreNegocio.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblNombreNegocio.Name = "lblNombreNegocio";
            this.lblNombreNegocio.Size = new System.Drawing.Size(232, 21);
            this.lblNombreNegocio.TabIndex = 0;
            this.lblNombreNegocio.Text = "*NOMBRE DEL NEGOCIO";
            // 
            // lblResponsable
            // 
            this.lblResponsable.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblResponsable.AutoSize = true;
            this.lblResponsable.BackColor = System.Drawing.Color.Transparent;
            this.lblResponsable.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResponsable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.lblResponsable.Location = new System.Drawing.Point(657, 15);
            this.lblResponsable.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblResponsable.Name = "lblResponsable";
            this.lblResponsable.Size = new System.Drawing.Size(331, 21);
            this.lblResponsable.TabIndex = 1;
            this.lblResponsable.Text = "*RESPONSABLE (nombre y apellido)";
            // 
            // txtNombreNegocio
            // 
            this.txtNombreNegocio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNombreNegocio.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNombreNegocio.Location = new System.Drawing.Point(48, 38);
            this.txtNombreNegocio.Margin = new System.Windows.Forms.Padding(3, 0, 20, 10);
            this.txtNombreNegocio.Name = "txtNombreNegocio";
            this.txtNombreNegocio.Size = new System.Drawing.Size(586, 31);
            this.txtNombreNegocio.TabIndex = 2;
            // 
            // txtResponsable
            // 
            this.txtResponsable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResponsable.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResponsable.Location = new System.Drawing.Point(657, 38);
            this.txtResponsable.Margin = new System.Windows.Forms.Padding(3, 0, 20, 10);
            this.txtResponsable.Name = "txtResponsable";
            this.txtResponsable.Size = new System.Drawing.Size(586, 31);
            this.txtResponsable.TabIndex = 3;
            // 
            // lblTelefono
            // 
            this.lblTelefono.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.BackColor = System.Drawing.Color.Transparent;
            this.lblTelefono.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.lblTelefono.Location = new System.Drawing.Point(48, 89);
            this.lblTelefono.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(117, 21);
            this.lblTelefono.TabIndex = 4;
            this.lblTelefono.Text = "*TELÉFONO";
            // 
            // lblDniCuil
            // 
            this.lblDniCuil.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDniCuil.AutoSize = true;
            this.lblDniCuil.BackColor = System.Drawing.Color.Transparent;
            this.lblDniCuil.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDniCuil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.lblDniCuil.Location = new System.Drawing.Point(657, 89);
            this.lblDniCuil.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblDniCuil.Name = "lblDniCuil";
            this.lblDniCuil.Size = new System.Drawing.Size(110, 21);
            this.lblDniCuil.TabIndex = 5;
            this.lblDniCuil.Text = "*DNI / CUIL";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTelefono.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTelefono.Location = new System.Drawing.Point(48, 112);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(3, 0, 20, 10);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(586, 31);
            this.txtTelefono.TabIndex = 6;
            this.txtTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SoloNumerosYGuiones_KeyPress);
            // 
            // txtDniCuil
            // 
            this.txtDniCuil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDniCuil.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDniCuil.Location = new System.Drawing.Point(657, 112);
            this.txtDniCuil.Margin = new System.Windows.Forms.Padding(3, 0, 20, 10);
            this.txtDniCuil.Name = "txtDniCuil";
            this.txtDniCuil.Size = new System.Drawing.Size(586, 31);
            this.txtDniCuil.TabIndex = 7;
            // 
            // lblCorreo
            // 
            this.lblCorreo.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCorreo.AutoSize = true;
            this.lblCorreo.BackColor = System.Drawing.Color.Transparent;
            this.lblCorreo.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCorreo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.lblCorreo.Location = new System.Drawing.Point(48, 163);
            this.lblCorreo.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(235, 21);
            this.lblCorreo.TabIndex = 8;
            this.lblCorreo.Text = "*CORREO ELÉCTRONICO";
            // 
            // lblDireccion
            // 
            this.lblDireccion.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblDireccion.AutoSize = true;
            this.lblDireccion.BackColor = System.Drawing.Color.Transparent;
            this.lblDireccion.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDireccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.lblDireccion.Location = new System.Drawing.Point(657, 163);
            this.lblDireccion.Margin = new System.Windows.Forms.Padding(3, 10, 3, 2);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(122, 21);
            this.lblDireccion.TabIndex = 9;
            this.lblDireccion.Text = "*DIRECCIÓN";
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEmail.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(48, 213);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 0, 20, 10);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(586, 31);
            this.txtEmail.TabIndex = 10;
            // 
            // txtDireccion
            // 
            this.txtDireccion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDireccion.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDireccion.Location = new System.Drawing.Point(657, 213);
            this.txtDireccion.Margin = new System.Windows.Forms.Padding(3, 0, 20, 10);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(586, 31);
            this.txtDireccion.TabIndex = 11;
            // 
            // lblRegistrarModificar
            // 
            this.lblRegistrarModificar.BackColor = System.Drawing.Color.Transparent;
            this.lblRegistrarModificar.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblRegistrarModificar.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegistrarModificar.Location = new System.Drawing.Point(9, 24);
            this.lblRegistrarModificar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRegistrarModificar.Name = "lblRegistrarModificar";
            this.lblRegistrarModificar.Padding = new System.Windows.Forms.Padding(9, 0, 0, 0);
            this.lblRegistrarModificar.Size = new System.Drawing.Size(1308, 42);
            this.lblRegistrarModificar.TabIndex = 0;
            this.lblRegistrarModificar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tlpBotones
            // 
            this.tlpBotones.ColumnCount = 4;
            this.tlpBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 191F));
            this.tlpBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 169F));
            this.tlpBotones.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 248F));
            this.tlpBotones.Controls.Add(this.btnVerHistorial, 0, 0);
            this.tlpBotones.Controls.Add(this.lblEtiqueta, 1, 0);
            this.tlpBotones.Controls.Add(this.btnCancelar, 2, 0);
            this.tlpBotones.Controls.Add(this.btnGuardar, 3, 0);
            this.tlpBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tlpBotones.Location = new System.Drawing.Point(9, 348);
            this.tlpBotones.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tlpBotones.Name = "tlpBotones";
            this.tlpBotones.RowCount = 1;
            this.tlpBotones.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBotones.Size = new System.Drawing.Size(1308, 75);
            this.tlpBotones.TabIndex = 2;
            // 
            // btnVerHistorial
            // 
            this.btnVerHistorial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.btnVerHistorial.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnVerHistorial.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerHistorial.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVerHistorial.ForeColor = System.Drawing.Color.White;
            this.btnVerHistorial.Location = new System.Drawing.Point(11, 12);
            this.btnVerHistorial.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.btnVerHistorial.Name = "btnVerHistorial";
            this.btnVerHistorial.Size = new System.Drawing.Size(169, 51);
            this.btnVerHistorial.TabIndex = 0;
            this.btnVerHistorial.Text = "Ver Historial";
            this.btnVerHistorial.UseVisualStyleBackColor = false;
            this.btnVerHistorial.Click += new System.EventHandler(this.btnVerHistorial_Click);
            // 
            // lblEtiqueta
            // 
            this.lblEtiqueta.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtiqueta.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEtiqueta.ForeColor = System.Drawing.SystemColors.ButtonShadow;
            this.lblEtiqueta.Location = new System.Drawing.Point(194, 0);
            this.lblEtiqueta.Name = "lblEtiqueta";
            this.lblEtiqueta.Size = new System.Drawing.Size(694, 75);
            this.lblEtiqueta.TabIndex = 1;
            this.lblEtiqueta.Text = "Campos con ( * ) son obligatorios";
            this.lblEtiqueta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancelar.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnCancelar.Location = new System.Drawing.Point(902, 12);
            this.btnCancelar.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(147, 51);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(92)))), ((int)(((byte)(45)))));
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(1071, 12);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(226, 51);
            this.btnGuardar.TabIndex = 3;
            this.btnGuardar.Text = "Guardar Cambios";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // FormClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Beige;
            this.ClientSize = new System.Drawing.Size(1326, 786);
            this.Controls.Add(this.pnlGrilla);
            this.Controls.Add(this.grbRegistrarModificar);
            this.Controls.Add(this.tlpSuperior);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MinimumSize = new System.Drawing.Size(1122, 786);
            this.Name = "FormClientes";
            this.Text = "Gestion de Clientes";
            this.Load += new System.EventHandler(this.FormClientes_Load);
            this.tlpSuperior.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlGrilla.ResumeLayout(false);
            this.pnlGrilla.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTablaClientes)).EndInit();
            this.grbRegistrarModificar.ResumeLayout(false);
            this.tlpCampos.ResumeLayout(false);
            this.tlpCampos.PerformLayout();
            this.tlpBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpSuperior;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBusquedaFiltrado;
        private System.Windows.Forms.Button btnAgregarCliente;
        private System.Windows.Forms.Panel pnlGrilla;
        private System.Windows.Forms.DataGridView dgvTablaClientes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmpresa;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefono;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCorreo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDniCuil;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDireccion;
        private System.Windows.Forms.GroupBox grbRegistrarModificar;
        private System.Windows.Forms.TableLayoutPanel tlpCampos;
        private System.Windows.Forms.TableLayoutPanel tlpBotones;
        private System.Windows.Forms.Button btnVerHistorial;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.TextBox txtDniCuil;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.Label lblDniCuil;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtResponsable;
        private System.Windows.Forms.Label lblResponsable;
        private System.Windows.Forms.TextBox txtNombreNegocio;
        private System.Windows.Forms.Label lblNombreNegocio;
        private System.Windows.Forms.Label lblRegistrarModificar;
        private System.Windows.Forms.Label lblEtiqueta;
        private System.Windows.Forms.Label lblAyuda;
    }
}