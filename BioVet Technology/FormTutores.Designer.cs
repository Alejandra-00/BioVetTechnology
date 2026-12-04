namespace BioVet_Technology
{
    partial class FormTutores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTutores));
            panelDeco = new Panel();
            pictureBoxLogo = new PictureBox();
            labelApartado = new Label();
            buttonCerrarTutores = new Button();
            groupBoxAcepCan = new GroupBox();
            buttonAceptar = new Button();
            buttonCancelar = new Button();
            groupBoxAcciones = new GroupBox();
            buttonImprimir = new Button();
            buttonAgregar = new Button();
            buttonModificar = new Button();
            listBox_SelectTutores = new ListBox();
            textBox_BuscarTutor = new TextBox();
            buttonBuscar = new Button();
            labelBuscar = new Label();
            panelBuscar = new Panel();
            textBox_TelefonoTutor = new TextBox();
            label_TelefonoTutor = new Label();
            textBox_MailTutor = new TextBox();
            textBox_IdTutor = new TextBox();
            label_NombreTutor = new Label();
            label_MailTutor = new Label();
            checkBox_TutorActivo = new CheckBox();
            label_IdTutor = new Label();
            textBox_NombreTutor = new TextBox();
            printDocument_Tutor = new System.Drawing.Printing.PrintDocument();
            panelDeco.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            groupBoxAcepCan.SuspendLayout();
            groupBoxAcciones.SuspendLayout();
            panelBuscar.SuspendLayout();
            SuspendLayout();
            // 
            // panelDeco
            // 
            panelDeco.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDeco.BackColor = Color.MidnightBlue;
            panelDeco.Controls.Add(pictureBoxLogo);
            panelDeco.Controls.Add(labelApartado);
            panelDeco.Controls.Add(buttonCerrarTutores);
            panelDeco.Location = new Point(2, 2);
            panelDeco.Name = "panelDeco";
            panelDeco.Size = new Size(1279, 78);
            panelDeco.TabIndex = 28;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Image = Properties.Resources.DESKNOVA__1_;
            pictureBoxLogo.Location = new Point(3, 3);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(81, 72);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 73;
            pictureBoxLogo.TabStop = false;
            // 
            // labelApartado
            // 
            labelApartado.AutoSize = true;
            labelApartado.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelApartado.ForeColor = Color.White;
            labelApartado.Location = new Point(93, 22);
            labelApartado.Name = "labelApartado";
            labelApartado.Size = new Size(169, 42);
            labelApartado.TabIndex = 29;
            labelApartado.Text = "Apartado";
            // 
            // buttonCerrarTutores
            // 
            buttonCerrarTutores.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCerrarTutores.AutoSize = true;
            buttonCerrarTutores.BackColor = Color.Transparent;
            buttonCerrarTutores.FlatStyle = FlatStyle.Flat;
            buttonCerrarTutores.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonCerrarTutores.ForeColor = Color.White;
            buttonCerrarTutores.Location = new Point(1209, 10);
            buttonCerrarTutores.Name = "buttonCerrarTutores";
            buttonCerrarTutores.Size = new Size(57, 58);
            buttonCerrarTutores.TabIndex = 32;
            buttonCerrarTutores.Text = "X";
            buttonCerrarTutores.UseVisualStyleBackColor = false;
            buttonCerrarTutores.Click += buttonCerrarTutores_Click;
            // 
            // groupBoxAcepCan
            // 
            groupBoxAcepCan.AutoSize = true;
            groupBoxAcepCan.Controls.Add(buttonAceptar);
            groupBoxAcepCan.Controls.Add(buttonCancelar);
            groupBoxAcepCan.Enabled = false;
            groupBoxAcepCan.Location = new Point(384, 560);
            groupBoxAcepCan.Name = "groupBoxAcepCan";
            groupBoxAcepCan.Size = new Size(496, 130);
            groupBoxAcepCan.TabIndex = 71;
            groupBoxAcepCan.TabStop = false;
            groupBoxAcepCan.Visible = false;
            // 
            // buttonAceptar
            // 
            buttonAceptar.BackColor = Color.MidnightBlue;
            buttonAceptar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonAceptar.ForeColor = Color.White;
            buttonAceptar.Location = new Point(6, 34);
            buttonAceptar.Name = "buttonAceptar";
            buttonAceptar.Size = new Size(242, 58);
            buttonAceptar.TabIndex = 17;
            buttonAceptar.Text = "ACEPTAR";
            buttonAceptar.UseVisualStyleBackColor = false;
            buttonAceptar.Click += buttonAceptar_Click;
            // 
            // buttonCancelar
            // 
            buttonCancelar.BackColor = Color.MidnightBlue;
            buttonCancelar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonCancelar.ForeColor = Color.White;
            buttonCancelar.Location = new Point(254, 34);
            buttonCancelar.Name = "buttonCancelar";
            buttonCancelar.Size = new Size(236, 58);
            buttonCancelar.TabIndex = 17;
            buttonCancelar.Text = "CANCELAR";
            buttonCancelar.UseVisualStyleBackColor = false;
            buttonCancelar.Click += buttonCancelar_Click;
            // 
            // groupBoxAcciones
            // 
            groupBoxAcciones.AutoSize = true;
            groupBoxAcciones.Controls.Add(buttonImprimir);
            groupBoxAcciones.Controls.Add(buttonAgregar);
            groupBoxAcciones.Controls.Add(buttonModificar);
            groupBoxAcciones.Location = new Point(3, 283);
            groupBoxAcciones.Name = "groupBoxAcciones";
            groupBoxAcciones.Size = new Size(255, 248);
            groupBoxAcciones.TabIndex = 26;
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
            buttonImprimir.Click += buttonImprimir_Click;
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
            buttonAgregar.Click += buttonAgregar_Click;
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
            buttonModificar.Click += buttonModificar_Click;
            // 
            // listBox_SelectTutores
            // 
            listBox_SelectTutores.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            listBox_SelectTutores.FormattingEnabled = true;
            listBox_SelectTutores.Location = new Point(231, 78);
            listBox_SelectTutores.Name = "listBox_SelectTutores";
            listBox_SelectTutores.ScrollAlwaysVisible = true;
            listBox_SelectTutores.Size = new Size(955, 332);
            listBox_SelectTutores.TabIndex = 31;
            listBox_SelectTutores.Visible = false;
            listBox_SelectTutores.Click += listBox_SelectTutores_Click;
            // 
            // textBox_BuscarTutor
            // 
            textBox_BuscarTutor.CharacterCasing = CharacterCasing.Upper;
            textBox_BuscarTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_BuscarTutor.Location = new Point(231, 19);
            textBox_BuscarTutor.Multiline = true;
            textBox_BuscarTutor.Name = "textBox_BuscarTutor";
            textBox_BuscarTutor.Size = new Size(955, 58);
            textBox_BuscarTutor.TabIndex = 30;
            textBox_BuscarTutor.TextChanged += textBox_BuscarTutor_TextChanged;
            textBox_BuscarTutor.KeyDown += textBox_BuscarTutor_KeyDown;
            // 
            // buttonBuscar
            // 
            buttonBuscar.Anchor = AnchorStyles.Top;
            buttonBuscar.BackColor = Color.MidnightBlue;
            buttonBuscar.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonBuscar.ForeColor = Color.White;
            buttonBuscar.Location = new Point(1961, 19);
            buttonBuscar.Name = "buttonBuscar";
            buttonBuscar.Size = new Size(242, 58);
            buttonBuscar.TabIndex = 28;
            buttonBuscar.Text = "BUSCAR";
            buttonBuscar.UseVisualStyleBackColor = false;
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
            // panelBuscar
            // 
            panelBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelBuscar.Controls.Add(labelBuscar);
            panelBuscar.Controls.Add(buttonBuscar);
            panelBuscar.Controls.Add(textBox_BuscarTutor);
            panelBuscar.Controls.Add(listBox_SelectTutores);
            panelBuscar.Location = new Point(2, 109);
            panelBuscar.Name = "panelBuscar";
            panelBuscar.Size = new Size(1279, 477);
            panelBuscar.TabIndex = 29;
            // 
            // textBox_TelefonoTutor
            // 
            textBox_TelefonoTutor.BackColor = Color.White;
            textBox_TelefonoTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_TelefonoTutor.Enabled = false;
            textBox_TelefonoTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_TelefonoTutor.ForeColor = Color.Black;
            textBox_TelefonoTutor.Location = new Point(505, 443);
            textBox_TelefonoTutor.Margin = new Padding(2);
            textBox_TelefonoTutor.MaxLength = 10;
            textBox_TelefonoTutor.Multiline = true;
            textBox_TelefonoTutor.Name = "textBox_TelefonoTutor";
            textBox_TelefonoTutor.Size = new Size(390, 50);
            textBox_TelefonoTutor.TabIndex = 97;
            textBox_TelefonoTutor.KeyDown += textBox_TelefonoTutor_KeyDown;
            textBox_TelefonoTutor.KeyPress += textBox_TelefonoTutor_KeyPress;
            // 
            // label_TelefonoTutor
            // 
            label_TelefonoTutor.AutoSize = true;
            label_TelefonoTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_TelefonoTutor.Location = new Point(314, 448);
            label_TelefonoTutor.Name = "label_TelefonoTutor";
            label_TelefonoTutor.Size = new Size(159, 42);
            label_TelefonoTutor.TabIndex = 86;
            label_TelefonoTutor.Text = "Teléfono";
            // 
            // textBox_MailTutor
            // 
            textBox_MailTutor.BackColor = Color.White;
            textBox_MailTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_MailTutor.CharacterCasing = CharacterCasing.Lower;
            textBox_MailTutor.Enabled = false;
            textBox_MailTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_MailTutor.ForeColor = Color.Black;
            textBox_MailTutor.Location = new Point(505, 387);
            textBox_MailTutor.Margin = new Padding(2);
            textBox_MailTutor.Multiline = true;
            textBox_MailTutor.Name = "textBox_MailTutor";
            textBox_MailTutor.Size = new Size(390, 50);
            textBox_MailTutor.TabIndex = 87;
            textBox_MailTutor.KeyDown += textBox_MailTutor_KeyDown;
            // 
            // textBox_IdTutor
            // 
            textBox_IdTutor.BackColor = Color.White;
            textBox_IdTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_IdTutor.Enabled = false;
            textBox_IdTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_IdTutor.ForeColor = Color.Black;
            textBox_IdTutor.Location = new Point(505, 278);
            textBox_IdTutor.Multiline = true;
            textBox_IdTutor.Name = "textBox_IdTutor";
            textBox_IdTutor.Size = new Size(221, 50);
            textBox_IdTutor.TabIndex = 92;
            // 
            // label_NombreTutor
            // 
            label_NombreTutor.AutoSize = true;
            label_NombreTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombreTutor.Location = new Point(314, 338);
            label_NombreTutor.Name = "label_NombreTutor";
            label_NombreTutor.Size = new Size(146, 42);
            label_NombreTutor.TabIndex = 83;
            label_NombreTutor.Text = "Nombre";
            // 
            // label_MailTutor
            // 
            label_MailTutor.AutoSize = true;
            label_MailTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_MailTutor.Location = new Point(314, 394);
            label_MailTutor.Name = "label_MailTutor";
            label_MailTutor.Size = new Size(86, 42);
            label_MailTutor.TabIndex = 88;
            label_MailTutor.Text = "Mail";
            // 
            // checkBox_TutorActivo
            // 
            checkBox_TutorActivo.AutoSize = true;
            checkBox_TutorActivo.Checked = true;
            checkBox_TutorActivo.CheckState = CheckState.Checked;
            checkBox_TutorActivo.Enabled = false;
            checkBox_TutorActivo.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            checkBox_TutorActivo.Location = new Point(505, 498);
            checkBox_TutorActivo.Name = "checkBox_TutorActivo";
            checkBox_TutorActivo.Size = new Size(153, 46);
            checkBox_TutorActivo.TabIndex = 84;
            checkBox_TutorActivo.Text = "Activo";
            checkBox_TutorActivo.UseVisualStyleBackColor = true;
            // 
            // label_IdTutor
            // 
            label_IdTutor.AutoSize = true;
            label_IdTutor.BackColor = SystemColors.Control;
            label_IdTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_IdTutor.ForeColor = SystemColors.ActiveCaptionText;
            label_IdTutor.Location = new Point(314, 283);
            label_IdTutor.Name = "label_IdTutor";
            label_IdTutor.Size = new Size(53, 42);
            label_IdTutor.TabIndex = 82;
            label_IdTutor.Text = "ID";
            // 
            // textBox_NombreTutor
            // 
            textBox_NombreTutor.BackColor = Color.White;
            textBox_NombreTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_NombreTutor.Enabled = false;
            textBox_NombreTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_NombreTutor.ForeColor = Color.Black;
            textBox_NombreTutor.Location = new Point(505, 333);
            textBox_NombreTutor.Multiline = true;
            textBox_NombreTutor.Name = "textBox_NombreTutor";
            textBox_NombreTutor.Size = new Size(561, 50);
            textBox_NombreTutor.TabIndex = 81;
            textBox_NombreTutor.KeyDown += textBox_NombreTutor_KeyDown;
            // 
            // printDocument_Tutor
            // 
            printDocument_Tutor.PrintPage += printDocument_Tutor_PrintPage;
            // 
            // FormTutores
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 846);
            Controls.Add(textBox_TelefonoTutor);
            Controls.Add(label_TelefonoTutor);
            Controls.Add(textBox_MailTutor);
            Controls.Add(textBox_IdTutor);
            Controls.Add(label_NombreTutor);
            Controls.Add(label_MailTutor);
            Controls.Add(checkBox_TutorActivo);
            Controls.Add(label_IdTutor);
            Controls.Add(textBox_NombreTutor);
            Controls.Add(panelDeco);
            Controls.Add(groupBoxAcepCan);
            Controls.Add(groupBoxAcciones);
            Controls.Add(panelBuscar);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormTutores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormTutores";
            FormClosing += FormTutores_FormClosing;
            Load += FormTutores_Load;
            panelDeco.ResumeLayout(false);
            panelDeco.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            groupBoxAcepCan.ResumeLayout(false);
            groupBoxAcciones.ResumeLayout(false);
            panelBuscar.ResumeLayout(false);
            panelBuscar.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panelDeco;
        private Button buttonCerrarTutores;
        private GroupBox groupBoxAcepCan;
        private Button buttonAceptar;
        private Button buttonCancelar;
        private GroupBox groupBoxAcciones;
        private Button buttonAgregar;
        private Button buttonModificar;
        private Label labelApartado;
        private PictureBox pictureBoxLogo;
        private ListBox listBox_SelectTutores;
        private TextBox textBox_BuscarTutor;
        private Button buttonBuscar;
        private Label labelBuscar;
        private Panel panelBuscar;
        private TextBox textBox_TelefonoTutor;
        private Label label_TelefonoTutor;
        private TextBox textBox_MailTutor;
        private TextBox textBox_IdTutor;
        private Label label_NombreTutor;
        private Label label_MailTutor;
        private CheckBox checkBox_TutorActivo;
        private Label label_IdTutor;
        private TextBox textBox_NombreTutor;
        private Button buttonImprimir;
        private System.Drawing.Printing.PrintDocument printDocument_Tutor;
    }
}