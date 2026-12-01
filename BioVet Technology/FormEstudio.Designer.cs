namespace BioVet_Technology
{
    partial class FormEstudio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEstudio));
            panelDeco = new Panel();
            buttonCerrarEstudio = new Button();
            panelBuscar = new Panel();
            comboBoxSelectEstudio = new ComboBox();
            tabPageModificar = new TabPage();
            checkBox_ModificarAnalito = new CheckBox();
            groupBox2 = new GroupBox();
            button1 = new Button();
            button2 = new Button();
            tabPage_AgregarAnalitos = new TabPage();
            checkBoxAgr_AnalitoActivo = new CheckBox();
            groupBox1 = new GroupBox();
            buttonAceptar = new Button();
            buttonCancelar = new Button();
            labelAgr_Medidas = new Label();
            textBoxAgr_NombreAnalito = new TextBox();
            textBoxAgr_Medidas = new TextBox();
            textBoxAgr_Referencias = new TextBox();
            labelAgr_Referencias = new Label();
            labelAgr_NombreAnalito = new Label();
            tabPage_Analitos = new TabPage();
            dataGridView_VerAnalitos = new DataGridView();
            checkBox_VerAnalitos = new CheckBox();
            button_ModificarAnalito = new Button();
            textBox_Referencias = new TextBox();
            textBox_IdAnalito = new TextBox();
            textBox_NombreAnalito = new TextBox();
            label_Referencias = new Label();
            label_NombreAnalito = new Label();
            label_IdAnalito = new Label();
            tabControlEstudio = new TabControl();
            pictureBoxLogo = new PictureBox();
            labelApartado = new Label();
            textBox_BuscarEstudio = new TextBox();
            panel1 = new Panel();
            labelBuscar = new Label();
            buttonBuscar = new Button();
            textBox_IdEstudio = new TextBox();
            label_NombreEstudio = new Label();
            checkBox_EstudioActivo = new CheckBox();
            label_IdEstudio = new Label();
            textBox_NombreEstudio = new TextBox();
            textBox_Medidas = new TextBox();
            label_Medidas = new Label();
            groupBoxAcciones = new GroupBox();
            buttonImprimir = new Button();
            buttonAgregar = new Button();
            buttonModificar = new Button();
            buttonAgr_Aceptar = new Button();
            buttonAgr_Cancelar = new Button();
            groupBoxAcepCan = new GroupBox();
            button_Aceptar = new Button();
            button_Cancelar = new Button();
            labelMod_Medidas = new Label();
            textBoxMod_Medidas = new TextBox();
            textBoxMod_Referencias = new TextBox();
            textBoxMod_IdAnalito = new TextBox();
            textBoxMod_Nombre = new TextBox();
            labelMod_Referencias = new Label();
            labelMod_Nombre = new Label();
            labelMod_IdAnalito = new Label();
            checkBoxMod_AnalitoActivo = new CheckBox();
            checkBox_AnalitoActivo = new CheckBox();
            buttonMod_Aceptar = new Button();
            buttonMod_Cancelar = new Button();
            panelDeco.SuspendLayout();
            panelBuscar.SuspendLayout();
            tabPageModificar.SuspendLayout();
            groupBox2.SuspendLayout();
            tabPage_AgregarAnalitos.SuspendLayout();
            groupBox1.SuspendLayout();
            tabPage_Analitos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_VerAnalitos).BeginInit();
            tabControlEstudio.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            panel1.SuspendLayout();
            groupBoxAcciones.SuspendLayout();
            groupBoxAcepCan.SuspendLayout();
            SuspendLayout();
            // 
            // panelDeco
            // 
            panelDeco.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDeco.BackColor = Color.MidnightBlue;
            panelDeco.Controls.Add(pictureBoxLogo);
            panelDeco.Controls.Add(labelApartado);
            panelDeco.Controls.Add(buttonCerrarEstudio);
            panelDeco.Location = new Point(2, 2);
            panelDeco.Name = "panelDeco";
            panelDeco.Size = new Size(1278, 78);
            panelDeco.TabIndex = 12;
            // 
            // buttonCerrarEstudio
            // 
            buttonCerrarEstudio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCerrarEstudio.AutoSize = true;
            buttonCerrarEstudio.BackColor = Color.Transparent;
            buttonCerrarEstudio.FlatStyle = FlatStyle.Flat;
            buttonCerrarEstudio.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonCerrarEstudio.ForeColor = Color.White;
            buttonCerrarEstudio.Location = new Point(1209, 10);
            buttonCerrarEstudio.Name = "buttonCerrarEstudio";
            buttonCerrarEstudio.Size = new Size(57, 58);
            buttonCerrarEstudio.TabIndex = 27;
            buttonCerrarEstudio.Text = "X";
            buttonCerrarEstudio.UseVisualStyleBackColor = false;
            buttonCerrarEstudio.Click += buttonCerrarEstudio_Click;
            // 
            // panelBuscar
            // 
            panelBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelBuscar.Controls.Add(comboBoxSelectEstudio);
            panelBuscar.Location = new Point(1, -93);
            panelBuscar.Name = "panelBuscar";
            panelBuscar.Size = new Size(1278, 95);
            panelBuscar.TabIndex = 14;
            // 
            // comboBoxSelectEstudio
            // 
            comboBoxSelectEstudio.FormattingEnabled = true;
            comboBoxSelectEstudio.Location = new Point(297, 28);
            comboBoxSelectEstudio.Name = "comboBoxSelectEstudio";
            comboBoxSelectEstudio.Size = new Size(1292, 40);
            comboBoxSelectEstudio.TabIndex = 28;
            // 
            // tabPageModificar
            // 
            tabPageModificar.BackColor = Color.MidnightBlue;
            tabPageModificar.Controls.Add(buttonMod_Aceptar);
            tabPageModificar.Controls.Add(buttonMod_Cancelar);
            tabPageModificar.Controls.Add(checkBoxMod_AnalitoActivo);
            tabPageModificar.Controls.Add(labelMod_Medidas);
            tabPageModificar.Controls.Add(checkBox_ModificarAnalito);
            tabPageModificar.Controls.Add(textBoxMod_Medidas);
            tabPageModificar.Controls.Add(groupBox2);
            tabPageModificar.Controls.Add(textBoxMod_Referencias);
            tabPageModificar.Controls.Add(textBoxMod_IdAnalito);
            tabPageModificar.Controls.Add(labelMod_IdAnalito);
            tabPageModificar.Controls.Add(textBoxMod_Nombre);
            tabPageModificar.Controls.Add(labelMod_Nombre);
            tabPageModificar.Controls.Add(labelMod_Referencias);
            tabPageModificar.Location = new Point(8, 55);
            tabPageModificar.Name = "tabPageModificar";
            tabPageModificar.Size = new Size(931, 414);
            tabPageModificar.TabIndex = 2;
            tabPageModificar.Text = "Modificar Analito";
            // 
            // checkBox_ModificarAnalito
            // 
            checkBox_ModificarAnalito.AutoSize = true;
            checkBox_ModificarAnalito.ForeColor = Color.White;
            checkBox_ModificarAnalito.Location = new Point(45, 449);
            checkBox_ModificarAnalito.Name = "checkBox_ModificarAnalito";
            checkBox_ModificarAnalito.Size = new Size(153, 46);
            checkBox_ModificarAnalito.TabIndex = 44;
            checkBox_ModificarAnalito.Text = "Activo";
            checkBox_ModificarAnalito.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.AutoSize = true;
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(button2);
            groupBox2.Location = new Point(45, 486);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(496, 140);
            groupBox2.TabIndex = 43;
            groupBox2.TabStop = false;
            groupBox2.Visible = false;
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(0, 34);
            button1.Name = "button1";
            button1.Size = new Size(242, 58);
            button1.TabIndex = 17;
            button1.Text = "ACEPTAR";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.BackColor = Color.MidnightBlue;
            button2.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(254, 34);
            button2.Name = "button2";
            button2.Size = new Size(236, 58);
            button2.TabIndex = 17;
            button2.Text = "CANCELAR";
            button2.UseVisualStyleBackColor = false;
            // 
            // tabPage_AgregarAnalitos
            // 
            tabPage_AgregarAnalitos.BackColor = Color.MidnightBlue;
            tabPage_AgregarAnalitos.Controls.Add(buttonAgr_Aceptar);
            tabPage_AgregarAnalitos.Controls.Add(checkBoxAgr_AnalitoActivo);
            tabPage_AgregarAnalitos.Controls.Add(buttonAgr_Cancelar);
            tabPage_AgregarAnalitos.Controls.Add(groupBox1);
            tabPage_AgregarAnalitos.Controls.Add(labelAgr_Medidas);
            tabPage_AgregarAnalitos.Controls.Add(textBoxAgr_NombreAnalito);
            tabPage_AgregarAnalitos.Controls.Add(textBoxAgr_Medidas);
            tabPage_AgregarAnalitos.Controls.Add(textBoxAgr_Referencias);
            tabPage_AgregarAnalitos.Controls.Add(labelAgr_Referencias);
            tabPage_AgregarAnalitos.Controls.Add(labelAgr_NombreAnalito);
            tabPage_AgregarAnalitos.Location = new Point(8, 55);
            tabPage_AgregarAnalitos.Name = "tabPage_AgregarAnalitos";
            tabPage_AgregarAnalitos.Padding = new Padding(3);
            tabPage_AgregarAnalitos.Size = new Size(931, 414);
            tabPage_AgregarAnalitos.TabIndex = 1;
            tabPage_AgregarAnalitos.Text = "Agregar Analitos";
            // 
            // checkBoxAgr_AnalitoActivo
            // 
            checkBoxAgr_AnalitoActivo.AutoSize = true;
            checkBoxAgr_AnalitoActivo.Checked = true;
            checkBoxAgr_AnalitoActivo.CheckState = CheckState.Checked;
            checkBoxAgr_AnalitoActivo.ForeColor = Color.White;
            checkBoxAgr_AnalitoActivo.Location = new Point(449, 200);
            checkBoxAgr_AnalitoActivo.Name = "checkBoxAgr_AnalitoActivo";
            checkBoxAgr_AnalitoActivo.Size = new Size(153, 46);
            checkBoxAgr_AnalitoActivo.TabIndex = 35;
            checkBoxAgr_AnalitoActivo.Text = "Activo";
            checkBoxAgr_AnalitoActivo.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.AutoSize = true;
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(buttonAceptar);
            groupBox1.Controls.Add(buttonCancelar);
            groupBox1.Location = new Point(49, 408);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(496, 140);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            groupBox1.Visible = false;
            // 
            // buttonAceptar
            // 
            buttonAceptar.BackColor = Color.MidnightBlue;
            buttonAceptar.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonAceptar.ForeColor = Color.White;
            buttonAceptar.Location = new Point(0, 34);
            buttonAceptar.Name = "buttonAceptar";
            buttonAceptar.Size = new Size(242, 58);
            buttonAceptar.TabIndex = 17;
            buttonAceptar.Text = "ACEPTAR";
            buttonAceptar.UseVisualStyleBackColor = false;
            // 
            // buttonCancelar
            // 
            buttonCancelar.BackColor = Color.MidnightBlue;
            buttonCancelar.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonCancelar.ForeColor = Color.White;
            buttonCancelar.Location = new Point(254, 34);
            buttonCancelar.Name = "buttonCancelar";
            buttonCancelar.Size = new Size(236, 58);
            buttonCancelar.TabIndex = 17;
            buttonCancelar.Text = "CANCELAR";
            buttonCancelar.UseVisualStyleBackColor = false;
            // 
            // labelAgr_Medidas
            // 
            labelAgr_Medidas.AutoSize = true;
            labelAgr_Medidas.Enabled = false;
            labelAgr_Medidas.ForeColor = Color.White;
            labelAgr_Medidas.Location = new Point(49, 144);
            labelAgr_Medidas.Name = "labelAgr_Medidas";
            labelAgr_Medidas.Size = new Size(154, 42);
            labelAgr_Medidas.TabIndex = 42;
            labelAgr_Medidas.Text = "Medidas";
            labelAgr_Medidas.Visible = false;
            // 
            // textBoxAgr_NombreAnalito
            // 
            textBoxAgr_NombreAnalito.Enabled = false;
            textBoxAgr_NombreAnalito.Location = new Point(55, 84);
            textBoxAgr_NombreAnalito.Multiline = true;
            textBoxAgr_NombreAnalito.Name = "textBoxAgr_NombreAnalito";
            textBoxAgr_NombreAnalito.Size = new Size(334, 57);
            textBoxAgr_NombreAnalito.TabIndex = 36;
            textBoxAgr_NombreAnalito.Visible = false;
            // 
            // textBoxAgr_Medidas
            // 
            textBoxAgr_Medidas.Enabled = false;
            textBoxAgr_Medidas.Location = new Point(55, 189);
            textBoxAgr_Medidas.Multiline = true;
            textBoxAgr_Medidas.Name = "textBoxAgr_Medidas";
            textBoxAgr_Medidas.Size = new Size(379, 57);
            textBoxAgr_Medidas.TabIndex = 41;
            textBoxAgr_Medidas.Visible = false;
            // 
            // textBoxAgr_Referencias
            // 
            textBoxAgr_Referencias.Enabled = false;
            textBoxAgr_Referencias.Location = new Point(395, 84);
            textBoxAgr_Referencias.Multiline = true;
            textBoxAgr_Referencias.Name = "textBoxAgr_Referencias";
            textBoxAgr_Referencias.Size = new Size(487, 57);
            textBoxAgr_Referencias.TabIndex = 39;
            textBoxAgr_Referencias.Visible = false;
            // 
            // labelAgr_Referencias
            // 
            labelAgr_Referencias.AutoSize = true;
            labelAgr_Referencias.Enabled = false;
            labelAgr_Referencias.ForeColor = Color.White;
            labelAgr_Referencias.Location = new Point(395, 39);
            labelAgr_Referencias.Name = "labelAgr_Referencias";
            labelAgr_Referencias.Size = new Size(212, 42);
            labelAgr_Referencias.TabIndex = 40;
            labelAgr_Referencias.Text = "Referencias";
            labelAgr_Referencias.Visible = false;
            // 
            // labelAgr_NombreAnalito
            // 
            labelAgr_NombreAnalito.AutoSize = true;
            labelAgr_NombreAnalito.Enabled = false;
            labelAgr_NombreAnalito.ForeColor = Color.White;
            labelAgr_NombreAnalito.Location = new Point(49, 39);
            labelAgr_NombreAnalito.Name = "labelAgr_NombreAnalito";
            labelAgr_NombreAnalito.Size = new Size(146, 42);
            labelAgr_NombreAnalito.TabIndex = 38;
            labelAgr_NombreAnalito.Text = "Nombre";
            labelAgr_NombreAnalito.Visible = false;
            // 
            // tabPage_Analitos
            // 
            tabPage_Analitos.BackColor = Color.MidnightBlue;
            tabPage_Analitos.Controls.Add(checkBox_AnalitoActivo);
            tabPage_Analitos.Controls.Add(label_Medidas);
            tabPage_Analitos.Controls.Add(checkBox_VerAnalitos);
            tabPage_Analitos.Controls.Add(button_ModificarAnalito);
            tabPage_Analitos.Controls.Add(textBox_Medidas);
            tabPage_Analitos.Controls.Add(textBox_Referencias);
            tabPage_Analitos.Controls.Add(textBox_IdAnalito);
            tabPage_Analitos.Controls.Add(textBox_NombreAnalito);
            tabPage_Analitos.Controls.Add(label_Referencias);
            tabPage_Analitos.Controls.Add(label_NombreAnalito);
            tabPage_Analitos.Controls.Add(label_IdAnalito);
            tabPage_Analitos.Controls.Add(dataGridView_VerAnalitos);
            tabPage_Analitos.Location = new Point(8, 55);
            tabPage_Analitos.Name = "tabPage_Analitos";
            tabPage_Analitos.Padding = new Padding(3);
            tabPage_Analitos.Size = new Size(931, 414);
            tabPage_Analitos.TabIndex = 0;
            tabPage_Analitos.Text = "Analitos";
            // 
            // dataGridView_VerAnalitos
            // 
            dataGridView_VerAnalitos.AllowUserToAddRows = false;
            dataGridView_VerAnalitos.AllowUserToDeleteRows = false;
            dataGridView_VerAnalitos.BackgroundColor = Color.White;
            dataGridView_VerAnalitos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_VerAnalitos.Location = new Point(30, 34);
            dataGridView_VerAnalitos.Name = "dataGridView_VerAnalitos";
            dataGridView_VerAnalitos.ReadOnly = true;
            dataGridView_VerAnalitos.RowHeadersWidth = 82;
            dataGridView_VerAnalitos.Size = new Size(872, 362);
            dataGridView_VerAnalitos.TabIndex = 0;
            // 
            // checkBox_VerAnalitos
            // 
            checkBox_VerAnalitos.AutoSize = true;
            checkBox_VerAnalitos.BackColor = Color.Transparent;
            checkBox_VerAnalitos.Font = new Font("Arial", 9F);
            checkBox_VerAnalitos.ForeColor = Color.White;
            checkBox_VerAnalitos.Location = new Point(30, 501);
            checkBox_VerAnalitos.Name = "checkBox_VerAnalitos";
            checkBox_VerAnalitos.Size = new Size(107, 31);
            checkBox_VerAnalitos.TabIndex = 27;
            checkBox_VerAnalitos.Text = "Activo";
            checkBox_VerAnalitos.UseVisualStyleBackColor = false;
            // 
            // button_ModificarAnalito
            // 
            button_ModificarAnalito.BackColor = Color.MidnightBlue;
            button_ModificarAnalito.Enabled = false;
            button_ModificarAnalito.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            button_ModificarAnalito.ForeColor = Color.White;
            button_ModificarAnalito.Location = new Point(242, 287);
            button_ModificarAnalito.Name = "button_ModificarAnalito";
            button_ModificarAnalito.Size = new Size(401, 63);
            button_ModificarAnalito.TabIndex = 24;
            button_ModificarAnalito.Text = "MODIFICAR ANALITO";
            button_ModificarAnalito.UseVisualStyleBackColor = false;
            // 
            // textBox_Referencias
            // 
            textBox_Referencias.BorderStyle = BorderStyle.FixedSingle;
            textBox_Referencias.Enabled = false;
            textBox_Referencias.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_Referencias.Location = new Point(242, 96);
            textBox_Referencias.Multiline = true;
            textBox_Referencias.Name = "textBox_Referencias";
            textBox_Referencias.Size = new Size(538, 57);
            textBox_Referencias.TabIndex = 30;
            textBox_Referencias.Visible = false;
            // 
            // textBox_IdAnalito
            // 
            textBox_IdAnalito.BorderStyle = BorderStyle.FixedSingle;
            textBox_IdAnalito.Enabled = false;
            textBox_IdAnalito.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_IdAnalito.Location = new Point(47, 96);
            textBox_IdAnalito.Multiline = true;
            textBox_IdAnalito.Name = "textBox_IdAnalito";
            textBox_IdAnalito.Size = new Size(178, 58);
            textBox_IdAnalito.TabIndex = 26;
            textBox_IdAnalito.Visible = false;
            // 
            // textBox_NombreAnalito
            // 
            textBox_NombreAnalito.BorderStyle = BorderStyle.FixedSingle;
            textBox_NombreAnalito.Enabled = false;
            textBox_NombreAnalito.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_NombreAnalito.Location = new Point(47, 202);
            textBox_NombreAnalito.Multiline = true;
            textBox_NombreAnalito.Name = "textBox_NombreAnalito";
            textBox_NombreAnalito.Size = new Size(334, 57);
            textBox_NombreAnalito.TabIndex = 27;
            textBox_NombreAnalito.Visible = false;
            // 
            // label_Referencias
            // 
            label_Referencias.AutoSize = true;
            label_Referencias.BackColor = Color.Transparent;
            label_Referencias.Enabled = false;
            label_Referencias.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_Referencias.ForeColor = Color.White;
            label_Referencias.Location = new Point(242, 51);
            label_Referencias.Name = "label_Referencias";
            label_Referencias.Size = new Size(212, 42);
            label_Referencias.TabIndex = 31;
            label_Referencias.Text = "Referencias";
            label_Referencias.Visible = false;
            // 
            // label_NombreAnalito
            // 
            label_NombreAnalito.AutoSize = true;
            label_NombreAnalito.BackColor = Color.Transparent;
            label_NombreAnalito.Enabled = false;
            label_NombreAnalito.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombreAnalito.ForeColor = Color.White;
            label_NombreAnalito.Location = new Point(47, 157);
            label_NombreAnalito.Name = "label_NombreAnalito";
            label_NombreAnalito.Size = new Size(146, 42);
            label_NombreAnalito.TabIndex = 29;
            label_NombreAnalito.Text = "Nombre";
            label_NombreAnalito.Visible = false;
            // 
            // label_IdAnalito
            // 
            label_IdAnalito.AutoSize = true;
            label_IdAnalito.BackColor = Color.Transparent;
            label_IdAnalito.Enabled = false;
            label_IdAnalito.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_IdAnalito.ForeColor = Color.White;
            label_IdAnalito.Location = new Point(47, 51);
            label_IdAnalito.Name = "label_IdAnalito";
            label_IdAnalito.Size = new Size(53, 42);
            label_IdAnalito.TabIndex = 28;
            label_IdAnalito.Text = "ID";
            label_IdAnalito.Visible = false;
            // 
            // tabControlEstudio
            // 
            tabControlEstudio.Controls.Add(tabPage_Analitos);
            tabControlEstudio.Controls.Add(tabPage_AgregarAnalitos);
            tabControlEstudio.Controls.Add(tabPageModificar);
            tabControlEstudio.Enabled = false;
            tabControlEstudio.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            tabControlEstudio.Location = new Point(298, 283);
            tabControlEstudio.Name = "tabControlEstudio";
            tabControlEstudio.SelectedIndex = 0;
            tabControlEstudio.Size = new Size(947, 477);
            tabControlEstudio.TabIndex = 22;
            tabControlEstudio.Visible = false;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Image = Properties.Resources.DESKNOVA__1_;
            pictureBoxLogo.Location = new Point(3, 3);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(81, 72);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 75;
            pictureBoxLogo.TabStop = false;
            // 
            // labelApartado
            // 
            labelApartado.AutoSize = true;
            labelApartado.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelApartado.ForeColor = Color.White;
            labelApartado.Location = new Point(91, 20);
            labelApartado.Name = "labelApartado";
            labelApartado.Size = new Size(169, 42);
            labelApartado.TabIndex = 74;
            labelApartado.Text = "Apartado";
            // 
            // textBox_BuscarEstudio
            // 
            textBox_BuscarEstudio.BorderStyle = BorderStyle.FixedSingle;
            textBox_BuscarEstudio.CharacterCasing = CharacterCasing.Upper;
            textBox_BuscarEstudio.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_BuscarEstudio.Location = new Point(231, 19);
            textBox_BuscarEstudio.Multiline = true;
            textBox_BuscarEstudio.Name = "textBox_BuscarEstudio";
            textBox_BuscarEstudio.Size = new Size(955, 49);
            textBox_BuscarEstudio.TabIndex = 30;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(labelBuscar);
            panel1.Controls.Add(buttonBuscar);
            panel1.Controls.Add(textBox_BuscarEstudio);
            panel1.Location = new Point(2, 109);
            panel1.Name = "panel1";
            panel1.Size = new Size(1279, 86);
            panel1.TabIndex = 30;
            // 
            // labelBuscar
            // 
            labelBuscar.AutoSize = true;
            labelBuscar.BackColor = Color.MidnightBlue;
            labelBuscar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelBuscar.ForeColor = Color.White;
            labelBuscar.Location = new Point(36, 19);
            labelBuscar.Name = "labelBuscar";
            labelBuscar.Size = new Size(156, 42);
            labelBuscar.TabIndex = 73;
            labelBuscar.Text = "BUSCAR";
            // 
            // buttonBuscar
            // 
            buttonBuscar.Anchor = AnchorStyles.Top;
            buttonBuscar.BackColor = Color.MidnightBlue;
            buttonBuscar.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonBuscar.ForeColor = Color.White;
            buttonBuscar.Location = new Point(2500, 19);
            buttonBuscar.Name = "buttonBuscar";
            buttonBuscar.Size = new Size(242, 58);
            buttonBuscar.TabIndex = 28;
            buttonBuscar.Text = "BUSCAR";
            buttonBuscar.UseVisualStyleBackColor = false;
            // 
            // textBox_IdEstudio
            // 
            textBox_IdEstudio.BackColor = Color.White;
            textBox_IdEstudio.BorderStyle = BorderStyle.FixedSingle;
            textBox_IdEstudio.Enabled = false;
            textBox_IdEstudio.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_IdEstudio.ForeColor = Color.Black;
            textBox_IdEstudio.Location = new Point(298, 216);
            textBox_IdEstudio.Multiline = true;
            textBox_IdEstudio.Name = "textBox_IdEstudio";
            textBox_IdEstudio.Size = new Size(222, 50);
            textBox_IdEstudio.TabIndex = 97;
            // 
            // label_NombreEstudio
            // 
            label_NombreEstudio.AutoSize = true;
            label_NombreEstudio.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombreEstudio.Location = new Point(549, 224);
            label_NombreEstudio.Name = "label_NombreEstudio";
            label_NombreEstudio.Size = new Size(146, 42);
            label_NombreEstudio.TabIndex = 95;
            label_NombreEstudio.Text = "Nombre";
            // 
            // checkBox_EstudioActivo
            // 
            checkBox_EstudioActivo.AutoSize = true;
            checkBox_EstudioActivo.Checked = true;
            checkBox_EstudioActivo.CheckState = CheckState.Checked;
            checkBox_EstudioActivo.Enabled = false;
            checkBox_EstudioActivo.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            checkBox_EstudioActivo.Location = new Point(1116, 216);
            checkBox_EstudioActivo.Name = "checkBox_EstudioActivo";
            checkBox_EstudioActivo.Size = new Size(153, 46);
            checkBox_EstudioActivo.TabIndex = 96;
            checkBox_EstudioActivo.Text = "Activo";
            checkBox_EstudioActivo.UseVisualStyleBackColor = true;
            // 
            // label_IdEstudio
            // 
            label_IdEstudio.AutoSize = true;
            label_IdEstudio.BackColor = SystemColors.Control;
            label_IdEstudio.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_IdEstudio.ForeColor = SystemColors.ActiveCaptionText;
            label_IdEstudio.Location = new Point(239, 218);
            label_IdEstudio.Name = "label_IdEstudio";
            label_IdEstudio.Size = new Size(53, 42);
            label_IdEstudio.TabIndex = 94;
            label_IdEstudio.Text = "ID";
            // 
            // textBox_NombreEstudio
            // 
            textBox_NombreEstudio.BackColor = Color.White;
            textBox_NombreEstudio.BorderStyle = BorderStyle.FixedSingle;
            textBox_NombreEstudio.Enabled = false;
            textBox_NombreEstudio.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_NombreEstudio.ForeColor = Color.Black;
            textBox_NombreEstudio.Location = new Point(701, 216);
            textBox_NombreEstudio.Multiline = true;
            textBox_NombreEstudio.Name = "textBox_NombreEstudio";
            textBox_NombreEstudio.Size = new Size(392, 50);
            textBox_NombreEstudio.TabIndex = 93;
            // 
            // textBox_Medidas
            // 
            textBox_Medidas.BorderStyle = BorderStyle.FixedSingle;
            textBox_Medidas.Enabled = false;
            textBox_Medidas.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_Medidas.Location = new Point(401, 201);
            textBox_Medidas.Multiline = true;
            textBox_Medidas.Name = "textBox_Medidas";
            textBox_Medidas.Size = new Size(379, 57);
            textBox_Medidas.TabIndex = 32;
            textBox_Medidas.Visible = false;
            // 
            // label_Medidas
            // 
            label_Medidas.AutoSize = true;
            label_Medidas.BackColor = Color.Transparent;
            label_Medidas.Enabled = false;
            label_Medidas.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_Medidas.ForeColor = Color.White;
            label_Medidas.Location = new Point(401, 156);
            label_Medidas.Name = "label_Medidas";
            label_Medidas.Size = new Size(154, 42);
            label_Medidas.TabIndex = 34;
            label_Medidas.Text = "Medidas";
            label_Medidas.Visible = false;
            // 
            // groupBoxAcciones
            // 
            groupBoxAcciones.AutoSize = true;
            groupBoxAcciones.Controls.Add(buttonImprimir);
            groupBoxAcciones.Controls.Add(buttonAgregar);
            groupBoxAcciones.Controls.Add(buttonModificar);
            groupBoxAcciones.Location = new Point(4, 283);
            groupBoxAcciones.Name = "groupBoxAcciones";
            groupBoxAcciones.Size = new Size(254, 248);
            groupBoxAcciones.TabIndex = 121;
            groupBoxAcciones.TabStop = false;
            // 
            // buttonImprimir
            // 
            buttonImprimir.BackColor = Color.MidnightBlue;
            buttonImprimir.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonImprimir.ForeColor = Color.White;
            buttonImprimir.Location = new Point(6, 152);
            buttonImprimir.Name = "buttonImprimir";
            buttonImprimir.Size = new Size(242, 58);
            buttonImprimir.TabIndex = 89;
            buttonImprimir.Text = "IMPRIMIR";
            buttonImprimir.UseVisualStyleBackColor = false;
            // 
            // buttonAgregar
            // 
            buttonAgregar.BackColor = Color.MidnightBlue;
            buttonAgregar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonAgregar.ForeColor = Color.White;
            buttonAgregar.Location = new Point(6, 29);
            buttonAgregar.Name = "buttonAgregar";
            buttonAgregar.Size = new Size(242, 58);
            buttonAgregar.TabIndex = 0;
            buttonAgregar.Text = "AGREGAR";
            buttonAgregar.UseVisualStyleBackColor = false;
            // 
            // buttonModificar
            // 
            buttonModificar.BackColor = Color.MidnightBlue;
            buttonModificar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonModificar.ForeColor = Color.White;
            buttonModificar.Location = new Point(6, 93);
            buttonModificar.Name = "buttonModificar";
            buttonModificar.Size = new Size(242, 58);
            buttonModificar.TabIndex = 23;
            buttonModificar.Text = "MODIFICAR";
            buttonModificar.UseVisualStyleBackColor = false;
            // 
            // buttonAgr_Aceptar
            // 
            buttonAgr_Aceptar.BackColor = Color.MidnightBlue;
            buttonAgr_Aceptar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonAgr_Aceptar.ForeColor = Color.White;
            buttonAgr_Aceptar.Location = new Point(55, 272);
            buttonAgr_Aceptar.Name = "buttonAgr_Aceptar";
            buttonAgr_Aceptar.Size = new Size(242, 58);
            buttonAgr_Aceptar.TabIndex = 18;
            buttonAgr_Aceptar.Text = "ACEPTAR";
            buttonAgr_Aceptar.UseVisualStyleBackColor = false;
            // 
            // buttonAgr_Cancelar
            // 
            buttonAgr_Cancelar.BackColor = Color.MidnightBlue;
            buttonAgr_Cancelar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonAgr_Cancelar.ForeColor = Color.White;
            buttonAgr_Cancelar.Location = new Point(303, 272);
            buttonAgr_Cancelar.Name = "buttonAgr_Cancelar";
            buttonAgr_Cancelar.Size = new Size(236, 58);
            buttonAgr_Cancelar.TabIndex = 19;
            buttonAgr_Cancelar.Text = "CANCELAR";
            buttonAgr_Cancelar.UseVisualStyleBackColor = false;
            // 
            // groupBoxAcepCan
            // 
            groupBoxAcepCan.AutoSize = true;
            groupBoxAcepCan.Controls.Add(button_Aceptar);
            groupBoxAcepCan.Controls.Add(button_Cancelar);
            groupBoxAcepCan.Enabled = false;
            groupBoxAcepCan.Location = new Point(549, 694);
            groupBoxAcepCan.Name = "groupBoxAcepCan";
            groupBoxAcepCan.Size = new Size(496, 140);
            groupBoxAcepCan.TabIndex = 123;
            groupBoxAcepCan.TabStop = false;
            groupBoxAcepCan.Visible = false;
            // 
            // button_Aceptar
            // 
            button_Aceptar.BackColor = Color.MidnightBlue;
            button_Aceptar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            button_Aceptar.ForeColor = Color.White;
            button_Aceptar.Location = new Point(6, 34);
            button_Aceptar.Name = "button_Aceptar";
            button_Aceptar.Size = new Size(242, 58);
            button_Aceptar.TabIndex = 17;
            button_Aceptar.Text = "ACEPTAR";
            button_Aceptar.UseVisualStyleBackColor = false;
            // 
            // button_Cancelar
            // 
            button_Cancelar.BackColor = Color.MidnightBlue;
            button_Cancelar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            button_Cancelar.ForeColor = Color.White;
            button_Cancelar.Location = new Point(254, 34);
            button_Cancelar.Name = "button_Cancelar";
            button_Cancelar.Size = new Size(236, 58);
            button_Cancelar.TabIndex = 17;
            button_Cancelar.Text = "CANCELAR";
            button_Cancelar.UseVisualStyleBackColor = false;
            // 
            // labelMod_Medidas
            // 
            labelMod_Medidas.AutoSize = true;
            labelMod_Medidas.BackColor = Color.Transparent;
            labelMod_Medidas.Enabled = false;
            labelMod_Medidas.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelMod_Medidas.ForeColor = Color.White;
            labelMod_Medidas.Location = new Point(399, 125);
            labelMod_Medidas.Name = "labelMod_Medidas";
            labelMod_Medidas.Size = new Size(154, 42);
            labelMod_Medidas.TabIndex = 131;
            labelMod_Medidas.Text = "Medidas";
            labelMod_Medidas.Visible = false;
            // 
            // textBoxMod_Medidas
            // 
            textBoxMod_Medidas.BorderStyle = BorderStyle.FixedSingle;
            textBoxMod_Medidas.Enabled = false;
            textBoxMod_Medidas.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBoxMod_Medidas.Location = new Point(399, 170);
            textBoxMod_Medidas.Multiline = true;
            textBoxMod_Medidas.Name = "textBoxMod_Medidas";
            textBoxMod_Medidas.Size = new Size(379, 57);
            textBoxMod_Medidas.TabIndex = 130;
            textBoxMod_Medidas.Visible = false;
            // 
            // textBoxMod_Referencias
            // 
            textBoxMod_Referencias.BorderStyle = BorderStyle.FixedSingle;
            textBoxMod_Referencias.Enabled = false;
            textBoxMod_Referencias.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBoxMod_Referencias.Location = new Point(240, 65);
            textBoxMod_Referencias.Multiline = true;
            textBoxMod_Referencias.Name = "textBoxMod_Referencias";
            textBoxMod_Referencias.Size = new Size(538, 57);
            textBoxMod_Referencias.TabIndex = 128;
            textBoxMod_Referencias.Visible = false;
            // 
            // textBoxMod_IdAnalito
            // 
            textBoxMod_IdAnalito.BorderStyle = BorderStyle.FixedSingle;
            textBoxMod_IdAnalito.Enabled = false;
            textBoxMod_IdAnalito.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBoxMod_IdAnalito.Location = new Point(45, 65);
            textBoxMod_IdAnalito.Multiline = true;
            textBoxMod_IdAnalito.Name = "textBoxMod_IdAnalito";
            textBoxMod_IdAnalito.Size = new Size(178, 58);
            textBoxMod_IdAnalito.TabIndex = 124;
            textBoxMod_IdAnalito.Visible = false;
            // 
            // textBoxMod_Nombre
            // 
            textBoxMod_Nombre.BorderStyle = BorderStyle.FixedSingle;
            textBoxMod_Nombre.Enabled = false;
            textBoxMod_Nombre.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBoxMod_Nombre.Location = new Point(45, 171);
            textBoxMod_Nombre.Multiline = true;
            textBoxMod_Nombre.Name = "textBoxMod_Nombre";
            textBoxMod_Nombre.Size = new Size(334, 57);
            textBoxMod_Nombre.TabIndex = 125;
            textBoxMod_Nombre.Visible = false;
            // 
            // labelMod_Referencias
            // 
            labelMod_Referencias.AutoSize = true;
            labelMod_Referencias.BackColor = Color.Transparent;
            labelMod_Referencias.Enabled = false;
            labelMod_Referencias.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelMod_Referencias.ForeColor = Color.White;
            labelMod_Referencias.Location = new Point(240, 20);
            labelMod_Referencias.Name = "labelMod_Referencias";
            labelMod_Referencias.Size = new Size(212, 42);
            labelMod_Referencias.TabIndex = 129;
            labelMod_Referencias.Text = "Referencias";
            labelMod_Referencias.Visible = false;
            // 
            // labelMod_Nombre
            // 
            labelMod_Nombre.AutoSize = true;
            labelMod_Nombre.BackColor = Color.Transparent;
            labelMod_Nombre.Enabled = false;
            labelMod_Nombre.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelMod_Nombre.ForeColor = Color.White;
            labelMod_Nombre.Location = new Point(45, 126);
            labelMod_Nombre.Name = "labelMod_Nombre";
            labelMod_Nombre.Size = new Size(146, 42);
            labelMod_Nombre.TabIndex = 127;
            labelMod_Nombre.Text = "Nombre";
            labelMod_Nombre.Visible = false;
            // 
            // labelMod_IdAnalito
            // 
            labelMod_IdAnalito.AutoSize = true;
            labelMod_IdAnalito.BackColor = Color.Transparent;
            labelMod_IdAnalito.Enabled = false;
            labelMod_IdAnalito.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelMod_IdAnalito.ForeColor = Color.White;
            labelMod_IdAnalito.Location = new Point(45, 20);
            labelMod_IdAnalito.Name = "labelMod_IdAnalito";
            labelMod_IdAnalito.Size = new Size(53, 42);
            labelMod_IdAnalito.TabIndex = 126;
            labelMod_IdAnalito.Text = "ID";
            labelMod_IdAnalito.Visible = false;
            // 
            // checkBoxMod_AnalitoActivo
            // 
            checkBoxMod_AnalitoActivo.AutoSize = true;
            checkBoxMod_AnalitoActivo.Checked = true;
            checkBoxMod_AnalitoActivo.CheckState = CheckState.Checked;
            checkBoxMod_AnalitoActivo.ForeColor = Color.White;
            checkBoxMod_AnalitoActivo.Location = new Point(45, 245);
            checkBoxMod_AnalitoActivo.Name = "checkBoxMod_AnalitoActivo";
            checkBoxMod_AnalitoActivo.Size = new Size(153, 46);
            checkBoxMod_AnalitoActivo.TabIndex = 124;
            checkBoxMod_AnalitoActivo.Text = "Activo";
            checkBoxMod_AnalitoActivo.UseVisualStyleBackColor = true;
            // 
            // checkBox_AnalitoActivo
            // 
            checkBox_AnalitoActivo.AutoSize = true;
            checkBox_AnalitoActivo.Checked = true;
            checkBox_AnalitoActivo.CheckState = CheckState.Checked;
            checkBox_AnalitoActivo.ForeColor = Color.White;
            checkBox_AnalitoActivo.Location = new Point(47, 265);
            checkBox_AnalitoActivo.Name = "checkBox_AnalitoActivo";
            checkBox_AnalitoActivo.Size = new Size(153, 46);
            checkBox_AnalitoActivo.TabIndex = 124;
            checkBox_AnalitoActivo.Text = "Activo";
            checkBox_AnalitoActivo.UseVisualStyleBackColor = true;
            // 
            // buttonMod_Aceptar
            // 
            buttonMod_Aceptar.BackColor = Color.MidnightBlue;
            buttonMod_Aceptar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonMod_Aceptar.ForeColor = Color.White;
            buttonMod_Aceptar.Location = new Point(249, 245);
            buttonMod_Aceptar.Name = "buttonMod_Aceptar";
            buttonMod_Aceptar.Size = new Size(242, 58);
            buttonMod_Aceptar.TabIndex = 124;
            buttonMod_Aceptar.Text = "ACEPTAR";
            buttonMod_Aceptar.UseVisualStyleBackColor = false;
            // 
            // buttonMod_Cancelar
            // 
            buttonMod_Cancelar.BackColor = Color.MidnightBlue;
            buttonMod_Cancelar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonMod_Cancelar.ForeColor = Color.White;
            buttonMod_Cancelar.Location = new Point(497, 245);
            buttonMod_Cancelar.Name = "buttonMod_Cancelar";
            buttonMod_Cancelar.Size = new Size(236, 58);
            buttonMod_Cancelar.TabIndex = 125;
            buttonMod_Cancelar.Text = "CANCELAR";
            buttonMod_Cancelar.UseVisualStyleBackColor = false;
            // 
            // FormEstudio
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1280, 846);
            Controls.Add(groupBoxAcepCan);
            Controls.Add(groupBoxAcciones);
            Controls.Add(textBox_IdEstudio);
            Controls.Add(label_NombreEstudio);
            Controls.Add(checkBox_EstudioActivo);
            Controls.Add(label_IdEstudio);
            Controls.Add(textBox_NombreEstudio);
            Controls.Add(panel1);
            Controls.Add(tabControlEstudio);
            Controls.Add(panelBuscar);
            Controls.Add(panelDeco);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormEstudio";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Administrar estudio";
            FormClosing += FormEstudio_FormClosing;
            panelDeco.ResumeLayout(false);
            panelDeco.PerformLayout();
            panelBuscar.ResumeLayout(false);
            tabPageModificar.ResumeLayout(false);
            tabPageModificar.PerformLayout();
            groupBox2.ResumeLayout(false);
            tabPage_AgregarAnalitos.ResumeLayout(false);
            tabPage_AgregarAnalitos.PerformLayout();
            groupBox1.ResumeLayout(false);
            tabPage_Analitos.ResumeLayout(false);
            tabPage_Analitos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView_VerAnalitos).EndInit();
            tabControlEstudio.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBoxAcciones.ResumeLayout(false);
            groupBoxAcepCan.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panelDeco;
        private Panel panelBuscar;
        private ComboBox comboBoxSelectInformes;
        private TabPage tabPageModificar;
        private CheckBox checkBox_ModificarAnalito;
        private GroupBox groupBox2;
        private Button button1;
        private Button button2;
        private TabPage tabPage_AgregarAnalitos;
        private CheckBox checkBoxAgr_AnalitoActivo;
        private GroupBox groupBox1;
        private Button buttonAceptar;
        private Button buttonCancelar;
        private Label labelAgr_Medidas;
        private TextBox textBoxAgr_NombreAnalito;
        private TextBox textBoxAgr_Medidas;
        private TextBox textBoxAgr_Referencias;
        private Label labelAgr_Referencias;
        private Label labelAgr_NombreAnalito;
        private TabPage tabPage_Analitos;
        private DataGridView dataGridView_VerAnalitos;
        private CheckBox checkBox_VerAnalitos;
        private Button button_ModificarAnalito;
        private TextBox textBox_Referencias;
        private TextBox textBox_IdAnalito;
        private TextBox textBox_NombreAnalito;
        private Label label_Referencias;
        private Label label_NombreAnalito;
        private Label label_IdAnalito;
        private TabControl tabControlEstudio;
        private CheckBox checkBox_InformeActivo;
        private Button buttonCerrarEstudio;
        private ComboBox comboBoxSelectEstudio;
        private PictureBox pictureBoxLogo;
        private Label labelApartado;
        private TextBox textBox_BuscarEstudio;
        private Panel panel1;
        private Label labelBuscar;
        private Button buttonBuscar;
        private TextBox textBox_IdEstudio;
        private Label label_NombreEstudio;
        private CheckBox checkBox_EstudioActivo;
        private Label label_IdEstudio;
        private TextBox textBox_NombreEstudio;
        private Label label_Medidas;
        private TextBox textBox_Medidas;
        private GroupBox groupBoxAcciones;
        private Button buttonImprimir;
        private Button buttonAgregar;
        private Button buttonModificar;
        private Button buttonAgr_Aceptar;
        private Button buttonAgr_Cancelar;
        private GroupBox groupBoxAcepCan;
        private Button button_Aceptar;
        private Button button_Cancelar;
        private Button buttonMod_Aceptar;
        private Button buttonMod_Cancelar;
        private CheckBox checkBoxMod_AnalitoActivo;
        private Label labelMod_Medidas;
        private TextBox textBoxMod_Medidas;
        private TextBox textBoxMod_Referencias;
        private TextBox textBoxMod_IdAnalito;
        private Label labelMod_IdAnalito;
        private TextBox textBoxMod_Nombre;
        private Label labelMod_Nombre;
        private Label labelMod_Referencias;
        private CheckBox checkBox_AnalitoActivo;
    }
}