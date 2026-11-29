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
            listBox_SelectTutores = new ListBox();
            textBox_BuscarTutor = new TextBox();
            buttonBuscar = new Button();
            panelBuscar = new Panel();
            labelBuscar = new Label();
            panelDeco = new Panel();
            pictureBoxLogo = new PictureBox();
            labelApartado = new Label();
            buttonCerrarTutores = new Button();
            groupBoxAcepCan = new GroupBox();
            buttonAceptar = new Button();
            buttonCancelar = new Button();
            groupBoxAcciones = new GroupBox();
            buttonAgregar = new Button();
            buttonModificar = new Button();
            textBox_MailTutor = new TextBox();
            textBox_IdTutor = new TextBox();
            label_MailTutor = new Label();
            label_IdTutor = new Label();
            label_TelefonoTutor = new Label();
            label_NombreTutor = new Label();
            textBox_TelefonoTutor = new TextBox();
            checkBox_TutorActivo = new CheckBox();
            textBox_NombreTutor = new TextBox();
            panelBuscar.SuspendLayout();
            panelDeco.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            groupBoxAcepCan.SuspendLayout();
            groupBoxAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // listBox_SelectTutores
            // 
            listBox_SelectTutores.FormattingEnabled = true;
            listBox_SelectTutores.Location = new Point(230, 78);
            listBox_SelectTutores.Name = "listBox_SelectTutores";
            listBox_SelectTutores.ScrollAlwaysVisible = true;
            listBox_SelectTutores.Size = new Size(954, 388);
            listBox_SelectTutores.TabIndex = 31;
            listBox_SelectTutores.Visible = false;
            // 
            // textBox_BuscarTutor
            // 
            textBox_BuscarTutor.CharacterCasing = CharacterCasing.Lower;
            textBox_BuscarTutor.Location = new Point(230, 19);
            textBox_BuscarTutor.Multiline = true;
            textBox_BuscarTutor.Name = "textBox_BuscarTutor";
            textBox_BuscarTutor.Size = new Size(954, 58);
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
            // panelBuscar
            // 
            panelBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelBuscar.Controls.Add(labelBuscar);
            panelBuscar.Controls.Add(buttonBuscar);
            panelBuscar.Controls.Add(textBox_BuscarTutor);
            panelBuscar.Controls.Add(listBox_SelectTutores);
            panelBuscar.Location = new Point(2, 182);
            panelBuscar.Name = "panelBuscar";
            panelBuscar.Size = new Size(1279, 476);
            panelBuscar.TabIndex = 29;
            // 
            // labelBuscar
            // 
            labelBuscar.AutoSize = true;
            labelBuscar.BackColor = Color.MidnightBlue;
            labelBuscar.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            labelBuscar.ForeColor = Color.White;
            labelBuscar.Location = new Point(36, 19);
            labelBuscar.Name = "labelBuscar";
            labelBuscar.Size = new Size(169, 45);
            labelBuscar.TabIndex = 73;
            labelBuscar.Text = "BUSCAR";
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
            labelApartado.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelApartado.ForeColor = Color.White;
            labelApartado.Location = new Point(93, 22);
            labelApartado.Name = "labelApartado";
            labelApartado.Size = new Size(157, 37);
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
            groupBoxAcepCan.Location = new Point(383, 664);
            groupBoxAcepCan.Name = "groupBoxAcepCan";
            groupBoxAcepCan.Size = new Size(496, 130);
            groupBoxAcepCan.TabIndex = 71;
            groupBoxAcepCan.TabStop = false;
            groupBoxAcepCan.Visible = false;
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
            buttonAceptar.Click += buttonAceptar_Click;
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
            buttonCancelar.Click += buttonCancelar_Click;
            // 
            // groupBoxAcciones
            // 
            groupBoxAcciones.Controls.Add(buttonAgregar);
            groupBoxAcciones.Controls.Add(buttonModificar);
            groupBoxAcciones.Location = new Point(5, 67);
            groupBoxAcciones.Name = "groupBoxAcciones";
            groupBoxAcciones.Size = new Size(496, 97);
            groupBoxAcciones.TabIndex = 26;
            groupBoxAcciones.TabStop = false;
            // 
            // buttonAgregar
            // 
            buttonAgregar.BackColor = Color.MidnightBlue;
            buttonAgregar.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonAgregar.ForeColor = Color.White;
            buttonAgregar.Location = new Point(0, 28);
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
            buttonModificar.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonModificar.ForeColor = Color.White;
            buttonModificar.Location = new Point(248, 28);
            buttonModificar.Name = "buttonModificar";
            buttonModificar.Size = new Size(242, 58);
            buttonModificar.TabIndex = 23;
            buttonModificar.Text = "MODIFICAR";
            buttonModificar.UseVisualStyleBackColor = false;
            buttonModificar.Click += buttonModificar_Click;
            // 
            // textBox_MailTutor
            // 
            textBox_MailTutor.BackColor = Color.White;
            textBox_MailTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_MailTutor.CharacterCasing = CharacterCasing.Lower;
            textBox_MailTutor.Font = new Font("Arial", 9F, FontStyle.Bold);
            textBox_MailTutor.ForeColor = Color.Black;
            textBox_MailTutor.Location = new Point(350, 507);
            textBox_MailTutor.Margin = new Padding(2);
            textBox_MailTutor.Multiline = true;
            textBox_MailTutor.Name = "textBox_MailTutor";
            textBox_MailTutor.Size = new Size(389, 50);
            textBox_MailTutor.TabIndex = 78;
            textBox_MailTutor.Visible = false;
            // 
            // textBox_IdTutor
            // 
            textBox_IdTutor.BackColor = Color.White;
            textBox_IdTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_IdTutor.Font = new Font("Arial", 9F, FontStyle.Bold);
            textBox_IdTutor.ForeColor = Color.Black;
            textBox_IdTutor.Location = new Point(350, 396);
            textBox_IdTutor.Multiline = true;
            textBox_IdTutor.Name = "textBox_IdTutor";
            textBox_IdTutor.Size = new Size(220, 50);
            textBox_IdTutor.TabIndex = 71;
            textBox_IdTutor.Visible = false;
            // 
            // label_MailTutor
            // 
            label_MailTutor.AutoSize = true;
            label_MailTutor.Font = new Font("Arial Black", 10F, FontStyle.Bold);
            label_MailTutor.Location = new Point(177, 519);
            label_MailTutor.Name = "label_MailTutor";
            label_MailTutor.Size = new Size(78, 38);
            label_MailTutor.TabIndex = 79;
            label_MailTutor.Text = "Mail";
            label_MailTutor.Visible = false;
            // 
            // label_IdTutor
            // 
            label_IdTutor.AutoSize = true;
            label_IdTutor.BackColor = SystemColors.Control;
            label_IdTutor.Font = new Font("Arial Black", 10F, FontStyle.Bold);
            label_IdTutor.ForeColor = SystemColors.ActiveCaptionText;
            label_IdTutor.Location = new Point(177, 408);
            label_IdTutor.Name = "label_IdTutor";
            label_IdTutor.Size = new Size(49, 38);
            label_IdTutor.TabIndex = 73;
            label_IdTutor.Text = "ID";
            label_IdTutor.Visible = false;
            // 
            // label_TelefonoTutor
            // 
            label_TelefonoTutor.AutoSize = true;
            label_TelefonoTutor.Font = new Font("Arial Black", 10F, FontStyle.Bold);
            label_TelefonoTutor.Location = new Point(177, 573);
            label_TelefonoTutor.Name = "label_TelefonoTutor";
            label_TelefonoTutor.Size = new Size(145, 38);
            label_TelefonoTutor.TabIndex = 77;
            label_TelefonoTutor.Text = "Teléfono";
            label_TelefonoTutor.Visible = false;
            // 
            // label_NombreTutor
            // 
            label_NombreTutor.AutoSize = true;
            label_NombreTutor.Font = new Font("Arial Black", 10F, FontStyle.Bold);
            label_NombreTutor.Location = new Point(177, 464);
            label_NombreTutor.Name = "label_NombreTutor";
            label_NombreTutor.Size = new Size(132, 38);
            label_NombreTutor.TabIndex = 74;
            label_NombreTutor.Text = "Nombre";
            label_NombreTutor.Visible = false;
            // 
            // textBox_TelefonoTutor
            // 
            textBox_TelefonoTutor.BackColor = Color.White;
            textBox_TelefonoTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_TelefonoTutor.Font = new Font("Arial", 9F, FontStyle.Bold);
            textBox_TelefonoTutor.ForeColor = Color.Black;
            textBox_TelefonoTutor.Location = new Point(350, 561);
            textBox_TelefonoTutor.Margin = new Padding(2);
            textBox_TelefonoTutor.MaxLength = 10;
            textBox_TelefonoTutor.Multiline = true;
            textBox_TelefonoTutor.Name = "textBox_TelefonoTutor";
            textBox_TelefonoTutor.Size = new Size(389, 50);
            textBox_TelefonoTutor.TabIndex = 76;
            textBox_TelefonoTutor.Visible = false;
            // 
            // checkBox_TutorActivo
            // 
            checkBox_TutorActivo.AutoSize = true;
            checkBox_TutorActivo.Font = new Font("Arial Black", 10F, FontStyle.Bold);
            checkBox_TutorActivo.Location = new Point(350, 616);
            checkBox_TutorActivo.Name = "checkBox_TutorActivo";
            checkBox_TutorActivo.Size = new Size(143, 42);
            checkBox_TutorActivo.TabIndex = 75;
            checkBox_TutorActivo.Text = "Activo";
            checkBox_TutorActivo.UseVisualStyleBackColor = true;
            checkBox_TutorActivo.Visible = false;
            // 
            // textBox_NombreTutor
            // 
            textBox_NombreTutor.BackColor = Color.White;
            textBox_NombreTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_NombreTutor.Font = new Font("Arial", 9F, FontStyle.Bold);
            textBox_NombreTutor.ForeColor = Color.Black;
            textBox_NombreTutor.Location = new Point(350, 452);
            textBox_NombreTutor.Multiline = true;
            textBox_NombreTutor.Name = "textBox_NombreTutor";
            textBox_NombreTutor.Size = new Size(560, 50);
            textBox_NombreTutor.TabIndex = 72;
            textBox_NombreTutor.Visible = false;
            // 
            // FormTutores
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 846);
            Controls.Add(panelBuscar);
            Controls.Add(groupBoxAcepCan);
            Controls.Add(panelDeco);
            Controls.Add(textBox_TelefonoTutor);
            Controls.Add(label_TelefonoTutor);
            Controls.Add(textBox_MailTutor);
            Controls.Add(textBox_IdTutor);
            Controls.Add(label_MailTutor);
            Controls.Add(label_IdTutor);
            Controls.Add(textBox_NombreTutor);
            Controls.Add(checkBox_TutorActivo);
            Controls.Add(label_NombreTutor);
            Controls.Add(groupBoxAcciones);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FormTutores";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormTutores";
            Activated += FormTutores_Activated;
            FormClosing += FormTutores_FormClosing;
            panelBuscar.ResumeLayout(false);
            panelBuscar.PerformLayout();
            panelDeco.ResumeLayout(false);
            panelDeco.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            groupBoxAcepCan.ResumeLayout(false);
            groupBoxAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox_SelectTutores;
        private TextBox textBox_BuscarTutor;
        private Button buttonBuscar;
        private Panel panelBuscar;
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
        private Label labelBuscar;
        private TextBox textBox_MailTutor;
        private TextBox textBox_IdTutor;
        private Label label_MailTutor;
        private Label label_IdTutor;
        private Label label_TelefonoTutor;
        private Label label_NombreTutor;
        private TextBox textBox_TelefonoTutor;
        private CheckBox checkBox_TutorActivo;
        private TextBox textBox_NombreTutor;
    }
}