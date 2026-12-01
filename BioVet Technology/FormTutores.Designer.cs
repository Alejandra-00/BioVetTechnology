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
            printDocument1 = new System.Drawing.Printing.PrintDocument();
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
            panelDeco.Location = new Point(1, 1);
            panelDeco.Margin = new Padding(2);
            panelDeco.Name = "panelDeco";
            panelDeco.Size = new Size(787, 49);
            panelDeco.TabIndex = 28;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.Image = Properties.Resources.DESKNOVA__1_;
            pictureBoxLogo.Location = new Point(2, 2);
            pictureBoxLogo.Margin = new Padding(2);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(50, 45);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 73;
            pictureBoxLogo.TabStop = false;
            // 
            // labelApartado
            // 
            labelApartado.AutoSize = true;
            labelApartado.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelApartado.ForeColor = Color.White;
            labelApartado.Location = new Point(57, 14);
            labelApartado.Margin = new Padding(2, 0, 2, 0);
            labelApartado.Name = "labelApartado";
            labelApartado.Size = new Size(109, 27);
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
            buttonCerrarTutores.Location = new Point(739, 6);
            buttonCerrarTutores.Margin = new Padding(2);
            buttonCerrarTutores.Name = "buttonCerrarTutores";
            buttonCerrarTutores.Size = new Size(40, 40);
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
            groupBoxAcepCan.Location = new Point(236, 350);
            groupBoxAcepCan.Margin = new Padding(2);
            groupBoxAcepCan.Name = "groupBoxAcepCan";
            groupBoxAcepCan.Padding = new Padding(2);
            groupBoxAcepCan.Size = new Size(305, 81);
            groupBoxAcepCan.TabIndex = 71;
            groupBoxAcepCan.TabStop = false;
            groupBoxAcepCan.Visible = false;
            // 
            // buttonAceptar
            // 
            buttonAceptar.BackColor = Color.MidnightBlue;
            buttonAceptar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonAceptar.ForeColor = Color.White;
            buttonAceptar.Location = new Point(4, 21);
            buttonAceptar.Margin = new Padding(2);
            buttonAceptar.Name = "buttonAceptar";
            buttonAceptar.Size = new Size(149, 36);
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
            buttonCancelar.Location = new Point(156, 21);
            buttonCancelar.Margin = new Padding(2);
            buttonCancelar.Name = "buttonCancelar";
            buttonCancelar.Size = new Size(145, 36);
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
            groupBoxAcciones.Location = new Point(2, 177);
            groupBoxAcciones.Margin = new Padding(2);
            groupBoxAcciones.Name = "groupBoxAcciones";
            groupBoxAcciones.Padding = new Padding(2);
            groupBoxAcciones.Size = new Size(157, 155);
            groupBoxAcciones.TabIndex = 26;
            groupBoxAcciones.TabStop = false;
            // 
            // buttonImprimir
            // 
            buttonImprimir.BackColor = Color.MidnightBlue;
            buttonImprimir.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonImprimir.ForeColor = Color.White;
            buttonImprimir.Location = new Point(4, 95);
            buttonImprimir.Margin = new Padding(2);
            buttonImprimir.Name = "buttonImprimir";
            buttonImprimir.Size = new Size(149, 36);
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
            buttonAgregar.Location = new Point(4, 18);
            buttonAgregar.Margin = new Padding(2);
            buttonAgregar.Name = "buttonAgregar";
            buttonAgregar.Size = new Size(149, 36);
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
            buttonModificar.Location = new Point(4, 58);
            buttonModificar.Margin = new Padding(2);
            buttonModificar.Name = "buttonModificar";
            buttonModificar.Size = new Size(149, 36);
            buttonModificar.TabIndex = 23;
            buttonModificar.Text = "MODIFICAR";
            buttonModificar.UseVisualStyleBackColor = false;
            buttonModificar.Click += buttonModificar_Click;
            // 
            // listBox_SelectTutores
            // 
            listBox_SelectTutores.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            listBox_SelectTutores.FormattingEnabled = true;
            listBox_SelectTutores.Location = new Point(142, 49);
            listBox_SelectTutores.Margin = new Padding(2);
            listBox_SelectTutores.Name = "listBox_SelectTutores";
            listBox_SelectTutores.ScrollAlwaysVisible = true;
            listBox_SelectTutores.Size = new Size(589, 212);
            listBox_SelectTutores.TabIndex = 31;
            listBox_SelectTutores.Visible = false;
            listBox_SelectTutores.Click += listBox_SelectTutores_Click;
            // 
            // textBox_BuscarTutor
            // 
            textBox_BuscarTutor.CharacterCasing = CharacterCasing.Upper;
            textBox_BuscarTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_BuscarTutor.Location = new Point(142, 12);
            textBox_BuscarTutor.Margin = new Padding(2);
            textBox_BuscarTutor.Multiline = true;
            textBox_BuscarTutor.Name = "textBox_BuscarTutor";
            textBox_BuscarTutor.Size = new Size(589, 38);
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
            buttonBuscar.Location = new Point(1207, 12);
            buttonBuscar.Margin = new Padding(2);
            buttonBuscar.Name = "buttonBuscar";
            buttonBuscar.Size = new Size(149, 36);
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
            labelBuscar.Location = new Point(22, 12);
            labelBuscar.Margin = new Padding(2, 0, 2, 0);
            labelBuscar.Name = "labelBuscar";
            labelBuscar.Size = new Size(102, 27);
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
            panelBuscar.Location = new Point(1, 68);
            panelBuscar.Margin = new Padding(2);
            panelBuscar.Name = "panelBuscar";
            panelBuscar.Size = new Size(787, 298);
            panelBuscar.TabIndex = 29;
            // 
            // textBox_TelefonoTutor
            // 
            textBox_TelefonoTutor.BackColor = Color.White;
            textBox_TelefonoTutor.BorderStyle = BorderStyle.FixedSingle;
            textBox_TelefonoTutor.Enabled = false;
            textBox_TelefonoTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_TelefonoTutor.ForeColor = Color.Black;
            textBox_TelefonoTutor.Location = new Point(311, 277);
            textBox_TelefonoTutor.Margin = new Padding(1);
            textBox_TelefonoTutor.MaxLength = 10;
            textBox_TelefonoTutor.Multiline = true;
            textBox_TelefonoTutor.Name = "textBox_TelefonoTutor";
            textBox_TelefonoTutor.Size = new Size(241, 32);
            textBox_TelefonoTutor.TabIndex = 97;
            textBox_TelefonoTutor.KeyDown += textBox_TelefonoTutor_KeyDown;
            textBox_TelefonoTutor.KeyPress += textBox_TelefonoTutor_KeyPress;
            // 
            // label_TelefonoTutor
            // 
            label_TelefonoTutor.AutoSize = true;
            label_TelefonoTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_TelefonoTutor.Location = new Point(193, 280);
            label_TelefonoTutor.Margin = new Padding(2, 0, 2, 0);
            label_TelefonoTutor.Name = "label_TelefonoTutor";
            label_TelefonoTutor.Size = new Size(103, 27);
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
            textBox_MailTutor.Location = new Point(311, 242);
            textBox_MailTutor.Margin = new Padding(1);
            textBox_MailTutor.Multiline = true;
            textBox_MailTutor.Name = "textBox_MailTutor";
            textBox_MailTutor.Size = new Size(241, 32);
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
            textBox_IdTutor.Location = new Point(311, 174);
            textBox_IdTutor.Margin = new Padding(2);
            textBox_IdTutor.Multiline = true;
            textBox_IdTutor.Name = "textBox_IdTutor";
            textBox_IdTutor.Size = new Size(137, 32);
            textBox_IdTutor.TabIndex = 92;
            // 
            // label_NombreTutor
            // 
            label_NombreTutor.AutoSize = true;
            label_NombreTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombreTutor.Location = new Point(193, 211);
            label_NombreTutor.Margin = new Padding(2, 0, 2, 0);
            label_NombreTutor.Name = "label_NombreTutor";
            label_NombreTutor.Size = new Size(94, 27);
            label_NombreTutor.TabIndex = 83;
            label_NombreTutor.Text = "Nombre";
            // 
            // label_MailTutor
            // 
            label_MailTutor.AutoSize = true;
            label_MailTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_MailTutor.Location = new Point(193, 246);
            label_MailTutor.Margin = new Padding(2, 0, 2, 0);
            label_MailTutor.Name = "label_MailTutor";
            label_MailTutor.Size = new Size(55, 27);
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
            checkBox_TutorActivo.Location = new Point(311, 311);
            checkBox_TutorActivo.Margin = new Padding(2);
            checkBox_TutorActivo.Name = "checkBox_TutorActivo";
            checkBox_TutorActivo.Size = new Size(101, 31);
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
            label_IdTutor.Location = new Point(193, 177);
            label_IdTutor.Margin = new Padding(2, 0, 2, 0);
            label_IdTutor.Name = "label_IdTutor";
            label_IdTutor.Size = new Size(34, 27);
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
            textBox_NombreTutor.Location = new Point(311, 208);
            textBox_NombreTutor.Margin = new Padding(2);
            textBox_NombreTutor.Multiline = true;
            textBox_NombreTutor.Name = "textBox_NombreTutor";
            textBox_NombreTutor.Size = new Size(346, 32);
            textBox_NombreTutor.TabIndex = 81;
            textBox_NombreTutor.KeyDown += textBox_NombreTutor_KeyDown;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage_1;
            // 
            // FormTutores
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(788, 529);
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
            Margin = new Padding(2);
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
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}