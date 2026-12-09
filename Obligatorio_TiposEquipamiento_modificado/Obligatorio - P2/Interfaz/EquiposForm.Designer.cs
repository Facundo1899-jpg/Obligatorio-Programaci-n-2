namespace Interfaz;

partial class EquiposForm
{
    private System.ComponentModel.IContainer? components = null;
    private System.Windows.Forms.TextBox txtNombre = null!;
    private System.Windows.Forms.TextBox txtTipo = null!;
    private System.Windows.Forms.ComboBox cmbEstado = null!;
    private System.Windows.Forms.ComboBox cmbDeposito = null!;
    private System.Windows.Forms.TextBox txtObservaciones = null!;
    private System.Windows.Forms.Button btnGuardar = null!;
    private System.Windows.Forms.Button btnModificar = null!;
    private System.Windows.Forms.Button btnEliminar = null!;
    private System.Windows.Forms.Button btnLimpiar = null!;
    private System.Windows.Forms.Button btnActualizar = null!;
    private System.Windows.Forms.DataGridView grilla = null!;
    private System.Windows.Forms.Label lblTitulo = null!;
    private System.Windows.Forms.Label lbl_txtObservaciones = null!;
    private System.Windows.Forms.Label lbl_cmbDeposito = null!;
    private System.Windows.Forms.Label lbl_cmbEstado = null!;
    private System.Windows.Forms.Label lbl_txtTipo = null!;
    private System.Windows.Forms.Label lbl_txtNombre = null!;
    private System.Windows.Forms.Panel panelCampos = null!;
    private System.Windows.Forms.FlowLayoutPanel panelBotones = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        txtNombre = new TextBox();
        txtTipo = new TextBox();
        cmbEstado = new ComboBox();
        cmbDeposito = new ComboBox();
        txtObservaciones = new TextBox();
        btnGuardar = new Button();
        btnModificar = new Button();
        btnEliminar = new Button();
        btnLimpiar = new Button();
        btnActualizar = new Button();
        grilla = new DataGridView();
        lblTitulo = new Label();
        lbl_txtObservaciones = new Label();
        lbl_cmbDeposito = new Label();
        lbl_cmbEstado = new Label();
        lbl_txtTipo = new Label();
        lbl_txtNombre = new Label();
        panelCampos = new Panel();
        lblEsIndividual = new Label();
        cmbEsIndividual = new ComboBox();
        panelBotones = new FlowLayoutPanel();
        txtCantidad = new TextBox();
        txtNumSerie = new TextBox();
        lblCantidad = new Label();
        lblNumSerie = new Label();
        ((System.ComponentModel.ISupportInitialize)grilla).BeginInit();
        panelCampos.SuspendLayout();
        panelBotones.SuspendLayout();
        SuspendLayout();
        // 
        // txtNombre
        // 
        txtNombre.Location = new Point(20, 22);
        txtNombre.Name = "txtNombre";
        txtNombre.Size = new Size(220, 24);
        txtNombre.TabIndex = 0;
        // 
        // txtTipo
        // 
        txtTipo.Location = new Point(280, 22);
        txtTipo.Name = "txtTipo";
        txtTipo.Size = new Size(220, 24);
        txtTipo.TabIndex = 2;
        // 
        // cmbEstado
        // 
        cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbEstado.Location = new Point(540, 22);
        cmbEstado.Name = "cmbEstado";
        cmbEstado.Size = new Size(210, 25);
        cmbEstado.TabIndex = 4;
        // 
        // cmbDeposito
        // 
        cmbDeposito.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbDeposito.Location = new Point(800, 22);
        cmbDeposito.Name = "cmbDeposito";
        cmbDeposito.Size = new Size(210, 25);
        cmbDeposito.TabIndex = 6;
        // 
        // txtObservaciones
        // 
        txtObservaciones.Location = new Point(20, 92);
        txtObservaciones.Name = "txtObservaciones";
        txtObservaciones.Size = new Size(220, 24);
        txtObservaciones.TabIndex = 8;
        // 
        // btnGuardar
        // 
        btnGuardar.BackColor = Color.FromArgb(35, 93, 150);
        btnGuardar.FlatStyle = FlatStyle.Flat;
        btnGuardar.ForeColor = Color.White;
        btnGuardar.Location = new Point(13, 8);
        btnGuardar.Margin = new Padding(8, 3, 8, 3);
        btnGuardar.Name = "btnGuardar";
        btnGuardar.Size = new Size(135, 38);
        btnGuardar.TabIndex = 0;
        btnGuardar.Text = "Guardar";
        btnGuardar.UseVisualStyleBackColor = false;
        // 
        // btnModificar
        // 
        btnModificar.BackColor = Color.FromArgb(35, 93, 150);
        btnModificar.FlatStyle = FlatStyle.Flat;
        btnModificar.ForeColor = Color.White;
        btnModificar.Location = new Point(164, 8);
        btnModificar.Margin = new Padding(8, 3, 8, 3);
        btnModificar.Name = "btnModificar";
        btnModificar.Size = new Size(135, 38);
        btnModificar.TabIndex = 1;
        btnModificar.Text = "Modificar";
        btnModificar.UseVisualStyleBackColor = false;
        // 
        // btnEliminar
        // 
        btnEliminar.BackColor = Color.FromArgb(35, 93, 150);
        btnEliminar.FlatStyle = FlatStyle.Flat;
        btnEliminar.ForeColor = Color.White;
        btnEliminar.Location = new Point(315, 8);
        btnEliminar.Margin = new Padding(8, 3, 8, 3);
        btnEliminar.Name = "btnEliminar";
        btnEliminar.Size = new Size(135, 38);
        btnEliminar.TabIndex = 2;
        btnEliminar.Text = "Eliminar";
        btnEliminar.UseVisualStyleBackColor = false;
        // 
        // btnLimpiar
        // 
        btnLimpiar.BackColor = Color.FromArgb(35, 93, 150);
        btnLimpiar.FlatStyle = FlatStyle.Flat;
        btnLimpiar.ForeColor = Color.White;
        btnLimpiar.Location = new Point(466, 8);
        btnLimpiar.Margin = new Padding(8, 3, 8, 3);
        btnLimpiar.Name = "btnLimpiar";
        btnLimpiar.Size = new Size(135, 38);
        btnLimpiar.TabIndex = 3;
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.UseVisualStyleBackColor = false;
        // 
        // btnActualizar
        // 
        btnActualizar.BackColor = Color.FromArgb(35, 93, 150);
        btnActualizar.FlatStyle = FlatStyle.Flat;
        btnActualizar.ForeColor = Color.White;
        btnActualizar.Location = new Point(617, 8);
        btnActualizar.Margin = new Padding(8, 3, 8, 3);
        btnActualizar.Name = "btnActualizar";
        btnActualizar.Size = new Size(135, 38);
        btnActualizar.TabIndex = 4;
        btnActualizar.Text = "Actualizar";
        btnActualizar.UseVisualStyleBackColor = false;
        // 
        // grilla
        // 
        grilla.AllowUserToAddRows = false;
        grilla.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grilla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grilla.BackgroundColor = Color.White;
        grilla.Location = new Point(20, 355);
        grilla.MultiSelect = false;
        grilla.Name = "grilla";
        grilla.ReadOnly = true;
        grilla.RowHeadersVisible = false;
        grilla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grilla.Size = new Size(1050, 340);
        grilla.TabIndex = 3;
        // 
        // lblTitulo
        // 
        lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTitulo.ForeColor = Color.FromArgb(35, 65, 95);
        lblTitulo.Location = new Point(20, 15);
        lblTitulo.Name = "lblTitulo";
        lblTitulo.Size = new Size(1050, 42);
        lblTitulo.TabIndex = 0;
        lblTitulo.Text = "GESTIÓN DE EQUIPAMIENTO";
        lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lbl_txtObservaciones
        // 
        lbl_txtObservaciones.AutoSize = true;
        lbl_txtObservaciones.Location = new Point(20, 70);
        lbl_txtObservaciones.Name = "lbl_txtObservaciones";
        lbl_txtObservaciones.Size = new Size(94, 17);
        lbl_txtObservaciones.TabIndex = 9;
        lbl_txtObservaciones.Text = "Observaciones";
        // 
        // lbl_cmbDeposito
        // 
        lbl_cmbDeposito.AutoSize = true;
        lbl_cmbDeposito.Location = new Point(800, 0);
        lbl_cmbDeposito.Name = "lbl_cmbDeposito";
        lbl_cmbDeposito.Size = new Size(61, 17);
        lbl_cmbDeposito.TabIndex = 7;
        lbl_cmbDeposito.Text = "Depósito";
        // 
        // lbl_cmbEstado
        // 
        lbl_cmbEstado.AutoSize = true;
        lbl_cmbEstado.Location = new Point(540, 0);
        lbl_cmbEstado.Name = "lbl_cmbEstado";
        lbl_cmbEstado.Size = new Size(48, 17);
        lbl_cmbEstado.TabIndex = 5;
        lbl_cmbEstado.Text = "Estado";
        // 
        // lbl_txtTipo
        // 
        lbl_txtTipo.AutoSize = true;
        lbl_txtTipo.Location = new Point(280, 0);
        lbl_txtTipo.Name = "lbl_txtTipo";
        lbl_txtTipo.Size = new Size(34, 17);
        lbl_txtTipo.TabIndex = 3;
        lbl_txtTipo.Text = "Tipo";
        // 
        // lbl_txtNombre
        // 
        lbl_txtNombre.AutoSize = true;
        lbl_txtNombre.Location = new Point(20, 0);
        lbl_txtNombre.Name = "lbl_txtNombre";
        lbl_txtNombre.Size = new Size(57, 17);
        lbl_txtNombre.TabIndex = 1;
        lbl_txtNombre.Text = "Nombre";
        // 
        // panelCampos
        // 
        panelCampos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        panelCampos.BackColor = Color.White;
        panelCampos.BorderStyle = BorderStyle.FixedSingle;
        panelCampos.Controls.Add(lblNumSerie);
        panelCampos.Controls.Add(lblCantidad);
        panelCampos.Controls.Add(txtNumSerie);
        panelCampos.Controls.Add(txtCantidad);
        panelCampos.Controls.Add(lblEsIndividual);
        panelCampos.Controls.Add(cmbEsIndividual);
        panelCampos.Controls.Add(txtNombre);
        panelCampos.Controls.Add(lbl_txtNombre);
        panelCampos.Controls.Add(txtTipo);
        panelCampos.Controls.Add(lbl_txtTipo);
        panelCampos.Controls.Add(cmbEstado);
        panelCampos.Controls.Add(lbl_cmbEstado);
        panelCampos.Controls.Add(cmbDeposito);
        panelCampos.Controls.Add(lbl_cmbDeposito);
        panelCampos.Controls.Add(txtObservaciones);
        panelCampos.Controls.Add(lbl_txtObservaciones);
        panelCampos.Location = new Point(20, 65);
        panelCampos.Name = "panelCampos";
        panelCampos.Size = new Size(1050, 205);
        panelCampos.TabIndex = 1;
        // 
        // lblEsIndividual
        // 
        lblEsIndividual.AutoSize = true;
        lblEsIndividual.Location = new Point(280, 70);
        lblEsIndividual.Name = "lblEsIndividual";
        lblEsIndividual.Size = new Size(80, 17);
        lblEsIndividual.TabIndex = 10;
        lblEsIndividual.Text = "Es individual";
        // 
        // cmbEsIndividual
        // 
        cmbEsIndividual.FormattingEnabled = true;
        cmbEsIndividual.Items.AddRange(new object[] { "Si", "No" });
        cmbEsIndividual.Location = new Point(280, 91);
        cmbEsIndividual.Name = "cmbEsIndividual";
        cmbEsIndividual.Size = new Size(220, 25);
        cmbEsIndividual.TabIndex = 4;
        // 
        // panelBotones
        // 
        panelBotones.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        panelBotones.Controls.Add(btnGuardar);
        panelBotones.Controls.Add(btnModificar);
        panelBotones.Controls.Add(btnEliminar);
        panelBotones.Controls.Add(btnLimpiar);
        panelBotones.Controls.Add(btnActualizar);
        panelBotones.Location = new Point(20, 285);
        panelBotones.Name = "panelBotones";
        panelBotones.Padding = new Padding(5);
        panelBotones.Size = new Size(1050, 55);
        panelBotones.TabIndex = 2;
        panelBotones.WrapContents = false;
        // 
        // txtCantidad
        // 
        txtCantidad.Location = new Point(800, 91);
        txtCantidad.Name = "txtCantidad";
        txtCantidad.Size = new Size(210, 24);
        txtCantidad.TabIndex = 11;
        // 
        // txtNumSerie
        // 
        txtNumSerie.Location = new Point(540, 93);
        txtNumSerie.Name = "txtNumSerie";
        txtNumSerie.Size = new Size(210, 24);
        txtNumSerie.TabIndex = 12;
        // 
        // lblCantidad
        // 
        lblCantidad.AutoSize = true;
        lblCantidad.Location = new Point(800, 70);
        lblCantidad.Name = "lblCantidad";
        lblCantidad.Size = new Size(60, 17);
        lblCantidad.TabIndex = 13;
        lblCantidad.Text = "Cantidad";
        // 
        // lblNumSerie
        // 
        lblNumSerie.AutoSize = true;
        lblNumSerie.Location = new Point(540, 70);
        lblNumSerie.Name = "lblNumSerie";
        lblNumSerie.Size = new Size(88, 17);
        lblNumSerie.TabIndex = 14;
        lblNumSerie.Text = "Numero serie";
        // 
        // EquiposForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(245, 247, 250);
        ClientSize = new Size(1100, 720);
        Controls.Add(lblTitulo);
        Controls.Add(panelCampos);
        Controls.Add(panelBotones);
        Controls.Add(grilla);
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(950, 650);
        Name = "EquiposForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Gestión de equipamiento";
        ((System.ComponentModel.ISupportInitialize)grilla).EndInit();
        panelCampos.ResumeLayout(false);
        panelCampos.PerformLayout();
        panelBotones.ResumeLayout(false);
        ResumeLayout(false);
    }

    private ComboBox cmbEsIndividual;
    private Label lblEsIndividual;
    private Label lblNumSerie;
    private Label lblCantidad;
    private TextBox txtNumSerie;
    private TextBox txtCantidad;
}
