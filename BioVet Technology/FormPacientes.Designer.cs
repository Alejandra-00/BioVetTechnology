namespace BioVet_Technology
{
    partial class FormPacientes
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
            textBox_RazaPaciente = new TextBox();
            label_RazaPaciente = new Label();
            textBox_EspeciePaciente = new TextBox();
            textBox_IdPaciente = new TextBox();
            label_EspeciePaciente = new Label();
            label_IdPaciente = new Label();
            textBox_NombrePaciente = new TextBox();
            checkBox_PacienteActivo = new CheckBox();
            label_NombrePaciente = new Label();
            label_SexoPaciente = new Label();
            label_NacimientoPaciente = new Label();
            textBox_SexoPaciente = new TextBox();
            dateTimePicker_Paciente = new DateTimePicker();
            pictureBoxLogo = new PictureBox();
            labelApartado = new Label();
            panelDeco = new Panel();
            buttonCerrarPacientes = new Button();
            buttonCerrarTutores = new Button();
            label_NombreTutor = new Label();
            comboBox_SelectTutor = new ComboBox();
            groupBoxAcepCan = new GroupBox();
            buttonAceptar = new Button();
            buttonCancelar = new Button();
            panelBuscar = new Panel();
            labelBuscar = new Label();
            buttonBuscar = new Button();
            textBox_BuscarPaciente = new TextBox();
            listBox_SelectPacientes = new ListBox();
            groupBoxAcciones = new GroupBox();
            buttonImprimir = new Button();
            buttonAgregar = new Button();
            buttonModificar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            panelDeco.SuspendLayout();
            groupBoxAcepCan.SuspendLayout();
            panelBuscar.SuspendLayout();
            groupBoxAcciones.SuspendLayout();
            SuspendLayout();
            // 
            // textBox_RazaPaciente
            // 
            textBox_RazaPaciente.BackColor = Color.White;
            textBox_RazaPaciente.BorderStyle = BorderStyle.FixedSingle;
            textBox_RazaPaciente.CharacterCasing = CharacterCasing.Upper;
            textBox_RazaPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_RazaPaciente.ForeColor = Color.Black;
            textBox_RazaPaciente.Location = new Point(829, 486);
            textBox_RazaPaciente.Margin = new Padding(2);
            textBox_RazaPaciente.MaxLength = 10;
            textBox_RazaPaciente.Multiline = true;
            textBox_RazaPaciente.Name = "textBox_RazaPaciente";
            textBox_RazaPaciente.Size = new Size(270, 50);
            textBox_RazaPaciente.TabIndex = 85;
            textBox_RazaPaciente.Visible = false;
            // 
            // label_RazaPaciente
            // 
            label_RazaPaciente.AutoSize = true;
            label_RazaPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_RazaPaciente.Location = new Point(829, 442);
            label_RazaPaciente.Name = "label_RazaPaciente";
            label_RazaPaciente.Size = new Size(98, 42);
            label_RazaPaciente.TabIndex = 86;
            label_RazaPaciente.Text = "Raza";
            label_RazaPaciente.Visible = false;
            // 
            // textBox_EspeciePaciente
            // 
            textBox_EspeciePaciente.BackColor = Color.White;
            textBox_EspeciePaciente.BorderStyle = BorderStyle.FixedSingle;
            textBox_EspeciePaciente.CharacterCasing = CharacterCasing.Upper;
            textBox_EspeciePaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_EspeciePaciente.ForeColor = Color.Black;
            textBox_EspeciePaciente.Location = new Point(526, 490);
            textBox_EspeciePaciente.Margin = new Padding(2);
            textBox_EspeciePaciente.Multiline = true;
            textBox_EspeciePaciente.Name = "textBox_EspeciePaciente";
            textBox_EspeciePaciente.Size = new Size(281, 50);
            textBox_EspeciePaciente.TabIndex = 87;
            textBox_EspeciePaciente.Visible = false;
            // 
            // textBox_IdPaciente
            // 
            textBox_IdPaciente.BackColor = Color.White;
            textBox_IdPaciente.BorderStyle = BorderStyle.FixedSingle;
            textBox_IdPaciente.CharacterCasing = CharacterCasing.Upper;
            textBox_IdPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_IdPaciente.ForeColor = Color.Black;
            textBox_IdPaciente.Location = new Point(281, 295);
            textBox_IdPaciente.Multiline = true;
            textBox_IdPaciente.Name = "textBox_IdPaciente";
            textBox_IdPaciente.Size = new Size(220, 50);
            textBox_IdPaciente.TabIndex = 80;
            textBox_IdPaciente.Visible = false;
            // 
            // label_EspeciePaciente
            // 
            label_EspeciePaciente.AutoSize = true;
            label_EspeciePaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_EspeciePaciente.Location = new Point(526, 446);
            label_EspeciePaciente.Name = "label_EspeciePaciente";
            label_EspeciePaciente.Size = new Size(148, 42);
            label_EspeciePaciente.TabIndex = 88;
            label_EspeciePaciente.Text = "Especie";
            label_EspeciePaciente.Visible = false;
            // 
            // label_IdPaciente
            // 
            label_IdPaciente.AutoSize = true;
            label_IdPaciente.BackColor = SystemColors.Control;
            label_IdPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_IdPaciente.ForeColor = SystemColors.ActiveCaptionText;
            label_IdPaciente.Location = new Point(281, 250);
            label_IdPaciente.Name = "label_IdPaciente";
            label_IdPaciente.Size = new Size(53, 42);
            label_IdPaciente.TabIndex = 82;
            label_IdPaciente.Text = "ID";
            label_IdPaciente.Visible = false;
            // 
            // textBox_NombrePaciente
            // 
            textBox_NombrePaciente.BackColor = Color.White;
            textBox_NombrePaciente.BorderStyle = BorderStyle.FixedSingle;
            textBox_NombrePaciente.CharacterCasing = CharacterCasing.Upper;
            textBox_NombrePaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_NombrePaciente.ForeColor = Color.Black;
            textBox_NombrePaciente.Location = new Point(281, 393);
            textBox_NombrePaciente.Multiline = true;
            textBox_NombrePaciente.Name = "textBox_NombrePaciente";
            textBox_NombrePaciente.Size = new Size(440, 50);
            textBox_NombrePaciente.TabIndex = 81;
            textBox_NombrePaciente.Visible = false;
            // 
            // checkBox_PacienteActivo
            // 
            checkBox_PacienteActivo.AutoSize = true;
            checkBox_PacienteActivo.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            checkBox_PacienteActivo.Location = new Point(651, 542);
            checkBox_PacienteActivo.Name = "checkBox_PacienteActivo";
            checkBox_PacienteActivo.Size = new Size(153, 46);
            checkBox_PacienteActivo.TabIndex = 84;
            checkBox_PacienteActivo.Text = "Activo";
            checkBox_PacienteActivo.UseVisualStyleBackColor = true;
            checkBox_PacienteActivo.Visible = false;
            // 
            // label_NombrePaciente
            // 
            label_NombrePaciente.AutoSize = true;
            label_NombrePaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombrePaciente.Location = new Point(281, 348);
            label_NombrePaciente.Name = "label_NombrePaciente";
            label_NombrePaciente.Size = new Size(146, 42);
            label_NombrePaciente.TabIndex = 83;
            label_NombrePaciente.Text = "Nombre";
            label_NombrePaciente.Visible = false;
            // 
            // label_SexoPaciente
            // 
            label_SexoPaciente.AutoSize = true;
            label_SexoPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_SexoPaciente.Location = new Point(281, 446);
            label_SexoPaciente.Name = "label_SexoPaciente";
            label_SexoPaciente.Size = new Size(98, 42);
            label_SexoPaciente.TabIndex = 89;
            label_SexoPaciente.Text = "Sexo";
            label_SexoPaciente.Visible = false;
            // 
            // label_NacimientoPaciente
            // 
            label_NacimientoPaciente.AutoSize = true;
            label_NacimientoPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NacimientoPaciente.Location = new Point(286, 542);
            label_NacimientoPaciente.Name = "label_NacimientoPaciente";
            label_NacimientoPaciente.Size = new Size(359, 42);
            label_NacimientoPaciente.TabIndex = 90;
            label_NacimientoPaciente.Text = "Fecha de nacimiento";
            label_NacimientoPaciente.Visible = false;
            // 
            // textBox_SexoPaciente
            // 
            textBox_SexoPaciente.BackColor = Color.White;
            textBox_SexoPaciente.BorderStyle = BorderStyle.FixedSingle;
            textBox_SexoPaciente.CharacterCasing = CharacterCasing.Upper;
            textBox_SexoPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_SexoPaciente.ForeColor = Color.Black;
            textBox_SexoPaciente.Location = new Point(286, 490);
            textBox_SexoPaciente.Margin = new Padding(2);
            textBox_SexoPaciente.MaxLength = 10;
            textBox_SexoPaciente.Multiline = true;
            textBox_SexoPaciente.Name = "textBox_SexoPaciente";
            textBox_SexoPaciente.Size = new Size(220, 50);
            textBox_SexoPaciente.TabIndex = 91;
            textBox_SexoPaciente.Visible = false;
            // 
            // dateTimePicker_Paciente
            // 
            dateTimePicker_Paciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            dateTimePicker_Paciente.Format = DateTimePickerFormat.Short;
            dateTimePicker_Paciente.Location = new Point(286, 587);
            dateTimePicker_Paciente.Name = "dateTimePicker_Paciente";
            dateTimePicker_Paciente.Size = new Size(261, 49);
            dateTimePicker_Paciente.TabIndex = 93;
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
            // panelDeco
            // 
            panelDeco.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDeco.BackColor = Color.MidnightBlue;
            panelDeco.Controls.Add(buttonCerrarPacientes);
            panelDeco.Controls.Add(pictureBoxLogo);
            panelDeco.Controls.Add(labelApartado);
            panelDeco.Controls.Add(buttonCerrarTutores);
            panelDeco.Location = new Point(2, 2);
            panelDeco.Name = "panelDeco";
            panelDeco.Size = new Size(1279, 78);
            panelDeco.TabIndex = 95;
            // 
            // buttonCerrarPacientes
            // 
            buttonCerrarPacientes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCerrarPacientes.AutoSize = true;
            buttonCerrarPacientes.BackColor = Color.Transparent;
            buttonCerrarPacientes.FlatStyle = FlatStyle.Flat;
            buttonCerrarPacientes.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonCerrarPacientes.ForeColor = Color.White;
            buttonCerrarPacientes.Location = new Point(1210, 10);
            buttonCerrarPacientes.Name = "buttonCerrarPacientes";
            buttonCerrarPacientes.Size = new Size(57, 58);
            buttonCerrarPacientes.TabIndex = 99;
            buttonCerrarPacientes.Text = "X";
            buttonCerrarPacientes.UseVisualStyleBackColor = false;
            buttonCerrarPacientes.Click += buttonCerrarPacientes_Click_1;
            // 
            // buttonCerrarTutores
            // 
            buttonCerrarTutores.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCerrarTutores.AutoSize = true;
            buttonCerrarTutores.BackColor = Color.Transparent;
            buttonCerrarTutores.FlatStyle = FlatStyle.Flat;
            buttonCerrarTutores.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonCerrarTutores.ForeColor = Color.White;
            buttonCerrarTutores.Location = new Point(2288, 10);
            buttonCerrarTutores.Name = "buttonCerrarTutores";
            buttonCerrarTutores.Size = new Size(57, 58);
            buttonCerrarTutores.TabIndex = 32;
            buttonCerrarTutores.Text = "X";
            buttonCerrarTutores.UseVisualStyleBackColor = false;
            // 
            // label_NombreTutor
            // 
            label_NombreTutor.AutoSize = true;
            label_NombreTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombreTutor.Location = new Point(748, 345);
            label_NombreTutor.Name = "label_NombreTutor";
            label_NombreTutor.Size = new Size(105, 42);
            label_NombreTutor.TabIndex = 99;
            label_NombreTutor.Text = "Tutor";
            label_NombreTutor.Visible = false;
            // 
            // comboBox_SelectTutor
            // 
            comboBox_SelectTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            comboBox_SelectTutor.FormattingEnabled = true;
            comboBox_SelectTutor.Location = new Point(748, 390);
            comboBox_SelectTutor.Name = "comboBox_SelectTutor";
            comboBox_SelectTutor.Size = new Size(351, 49);
            comboBox_SelectTutor.TabIndex = 100;
            // 
            // groupBoxAcepCan
            // 
            groupBoxAcepCan.AutoSize = true;
            groupBoxAcepCan.Controls.Add(buttonAceptar);
            groupBoxAcepCan.Controls.Add(buttonCancelar);
            groupBoxAcepCan.Enabled = false;
            groupBoxAcepCan.Location = new Point(431, 642);
            groupBoxAcepCan.Name = "groupBoxAcepCan";
            groupBoxAcepCan.Size = new Size(496, 130);
            groupBoxAcepCan.TabIndex = 102;
            groupBoxAcepCan.TabStop = false;
            groupBoxAcepCan.Visible = false;
            // 
            // buttonAceptar
            // 
            buttonAceptar.BackColor = Color.MidnightBlue;
            buttonAceptar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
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
            buttonCancelar.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonCancelar.ForeColor = Color.White;
            buttonCancelar.Location = new Point(254, 34);
            buttonCancelar.Name = "buttonCancelar";
            buttonCancelar.Size = new Size(236, 58);
            buttonCancelar.TabIndex = 17;
            buttonCancelar.Text = "CANCELAR";
            buttonCancelar.UseVisualStyleBackColor = false;
            // 
            // panelBuscar
            // 
            panelBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelBuscar.Controls.Add(labelBuscar);
            panelBuscar.Controls.Add(buttonBuscar);
            panelBuscar.Controls.Add(textBox_BuscarPaciente);
            panelBuscar.Controls.Add(listBox_SelectPacientes);
            panelBuscar.Location = new Point(2, 109);
            panelBuscar.Name = "panelBuscar";
            panelBuscar.Size = new Size(1279, 476);
            panelBuscar.TabIndex = 104;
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
            buttonBuscar.Location = new Point(3039, 19);
            buttonBuscar.Name = "buttonBuscar";
            buttonBuscar.Size = new Size(242, 58);
            buttonBuscar.TabIndex = 28;
            buttonBuscar.Text = "BUSCAR";
            buttonBuscar.UseVisualStyleBackColor = false;
            // 
            // textBox_BuscarPaciente
            // 
            textBox_BuscarPaciente.CharacterCasing = CharacterCasing.Upper;
            textBox_BuscarPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_BuscarPaciente.Location = new Point(231, 19);
            textBox_BuscarPaciente.Multiline = true;
            textBox_BuscarPaciente.Name = "textBox_BuscarPaciente";
            textBox_BuscarPaciente.Size = new Size(955, 58);
            textBox_BuscarPaciente.TabIndex = 30;
            // 
            // listBox_SelectPacientes
            // 
            listBox_SelectPacientes.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            listBox_SelectPacientes.FormattingEnabled = true;
            listBox_SelectPacientes.Location = new Point(231, 78);
            listBox_SelectPacientes.Name = "listBox_SelectPacientes";
            listBox_SelectPacientes.ScrollAlwaysVisible = true;
            listBox_SelectPacientes.Size = new Size(955, 373);
            listBox_SelectPacientes.TabIndex = 31;
            listBox_SelectPacientes.Visible = false;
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
            groupBoxAcciones.TabIndex = 103;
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
            // FormPacientes
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 846);
            Controls.Add(groupBoxAcciones);
            Controls.Add(groupBoxAcepCan);
            Controls.Add(comboBox_SelectTutor);
            Controls.Add(label_NombreTutor);
            Controls.Add(panelDeco);
            Controls.Add(dateTimePicker_Paciente);
            Controls.Add(textBox_SexoPaciente);
            Controls.Add(label_NacimientoPaciente);
            Controls.Add(label_SexoPaciente);
            Controls.Add(textBox_RazaPaciente);
            Controls.Add(label_RazaPaciente);
            Controls.Add(textBox_EspeciePaciente);
            Controls.Add(textBox_IdPaciente);
            Controls.Add(label_EspeciePaciente);
            Controls.Add(label_IdPaciente);
            Controls.Add(textBox_NombrePaciente);
            Controls.Add(checkBox_PacienteActivo);
            Controls.Add(label_NombrePaciente);
            Controls.Add(panelBuscar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormPacientes";
            StartPosition = FormStartPosition.CenterScreen;
            FormClosing += FormPacientes_FormClosing;
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            panelDeco.ResumeLayout(false);
            panelDeco.PerformLayout();
            groupBoxAcepCan.ResumeLayout(false);
            panelBuscar.ResumeLayout(false);
            panelBuscar.PerformLayout();
            groupBoxAcciones.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private GroupBox groupBox;
        private TextBox textBox_RazaPaciente;
        private Label label_RazaPaciente;
        private TextBox textBox_EspeciePaciente;
        private TextBox textBox_IdPaciente;
        private Label label_EspeciePaciente;
        private Label label_IdPaciente;
        private TextBox textBox_NombrePaciente;
        private CheckBox checkBox_PacienteActivo;
        private Label label_NombrePaciente;
        private Label label_SexoPaciente;
        private Label label_NacimientoPaciente;
        private TextBox textBox_SexoPaciente;
        private DateTimePicker dateTimePicker_Paciente;
        private PictureBox pictureBoxLogo;
        private Label labelApartado;
        private Panel panelDeco;
        private Button buttonCerrarTutores;
        private Button buttonCerrarPacientes;
        private Label label_NombreTutor;
        private ComboBox comboBox_SelectTutor;
        private GroupBox groupBoxAcepCan;
        private Button buttonAceptar;
        private Button buttonCancelar;
        private Panel panelBuscar;
        private Label labelBuscar;
        private Button buttonBuscar;
        private TextBox textBox_BuscarPaciente;
        private ListBox listBox_SelectPacientes;
        private GroupBox groupBoxAcciones;
        private Button buttonImprimir;
        private Button buttonAgregar;
        private Button buttonModificar;
    }
}