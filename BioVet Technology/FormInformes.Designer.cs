namespace BioVet_Technology
{
    partial class FormInformes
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
            panelDeco = new Panel();
            pictureBoxLogo = new PictureBox();
            buttonCerrarInformes = new Button();
            labelApartado = new Label();
            comboBox_NombreTutor = new ComboBox();
            label_NombreTutor = new Label();
            dateTimePicker_Informe = new DateTimePicker();
            label_NacimientoPaciente = new Label();
            Label_NombreVeterinario = new Label();
            label_Estudio = new Label();
            label_IdInforme = new Label();
            checkBox_InformeActivo = new CheckBox();
            label_NombrePaciente = new Label();
            comboBox_NombrePaciente = new ComboBox();
            comboBox_Estudios = new ComboBox();
            comboBox_NombreVeterinario = new ComboBox();
            panelBuscar = new Panel();
            comboBox_BuscarInforme = new ComboBox();
            labelBuscar = new Label();
            buttonBuscar = new Button();
            groupBoxAcciones = new GroupBox();
            buttonImprimir = new Button();
            buttonAgregar = new Button();
            buttonModificar = new Button();
            groupBoxAcepCan = new GroupBox();
            buttonAceptar = new Button();
            buttonCancelar = new Button();
            textBox_IdInforme = new TextBox();
            panelDeco.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            panelBuscar.SuspendLayout();
            groupBoxAcciones.SuspendLayout();
            groupBoxAcepCan.SuspendLayout();
            SuspendLayout();
            // 
            // panelDeco
            // 
            panelDeco.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelDeco.BackColor = Color.MidnightBlue;
            panelDeco.Controls.Add(pictureBoxLogo);
            panelDeco.Controls.Add(buttonCerrarInformes);
            panelDeco.Location = new Point(2, 2);
            panelDeco.Name = "panelDeco";
            panelDeco.Size = new Size(1282, 78);
            panelDeco.TabIndex = 15;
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
            // buttonCerrarInformes
            // 
            buttonCerrarInformes.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCerrarInformes.AutoSize = true;
            buttonCerrarInformes.BackColor = Color.Transparent;
            buttonCerrarInformes.FlatStyle = FlatStyle.Flat;
            buttonCerrarInformes.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonCerrarInformes.ForeColor = Color.White;
            buttonCerrarInformes.Location = new Point(1209, 10);
            buttonCerrarInformes.Name = "buttonCerrarInformes";
            buttonCerrarInformes.Size = new Size(57, 58);
            buttonCerrarInformes.TabIndex = 17;
            buttonCerrarInformes.Text = "X";
            buttonCerrarInformes.UseVisualStyleBackColor = false;
            buttonCerrarInformes.Click += buttonCerrarInformes_Click;
            // 
            // labelApartado
            // 
            labelApartado.AutoSize = true;
            labelApartado.BackColor = Color.MidnightBlue;
            labelApartado.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            labelApartado.ForeColor = Color.White;
            labelApartado.Location = new Point(93, 22);
            labelApartado.Name = "labelApartado";
            labelApartado.Size = new Size(169, 42);
            labelApartado.TabIndex = 29;
            labelApartado.Text = "Apartado";
            // 
            // comboBox_NombreTutor
            // 
            comboBox_NombreTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            comboBox_NombreTutor.FormattingEnabled = true;
            comboBox_NombreTutor.Location = new Point(317, 376);
            comboBox_NombreTutor.Name = "comboBox_NombreTutor";
            comboBox_NombreTutor.Size = new Size(421, 49);
            comboBox_NombreTutor.TabIndex = 115;
            // 
            // label_NombreTutor
            // 
            label_NombreTutor.AutoSize = true;
            label_NombreTutor.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombreTutor.Location = new Point(317, 331);
            label_NombreTutor.Name = "label_NombreTutor";
            label_NombreTutor.Size = new Size(105, 42);
            label_NombreTutor.TabIndex = 114;
            label_NombreTutor.Text = "Tutor";
            label_NombreTutor.Visible = false;
            // 
            // dateTimePicker_Informe
            // 
            dateTimePicker_Informe.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            dateTimePicker_Informe.Format = DateTimePickerFormat.Short;
            dateTimePicker_Informe.Location = new Point(640, 471);
            dateTimePicker_Informe.Name = "dateTimePicker_Informe";
            dateTimePicker_Informe.Size = new Size(261, 49);
            dateTimePicker_Informe.TabIndex = 113;
            dateTimePicker_Informe.ValueChanged += dateTimePicker_Paciente_ValueChanged;
            // 
            // label_NacimientoPaciente
            // 
            label_NacimientoPaciente.AutoSize = true;
            label_NacimientoPaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NacimientoPaciente.Location = new Point(640, 426);
            label_NacimientoPaciente.Name = "label_NacimientoPaciente";
            label_NacimientoPaciente.Size = new Size(116, 42);
            label_NacimientoPaciente.TabIndex = 111;
            label_NacimientoPaciente.Text = "Fecha";
            label_NacimientoPaciente.Visible = false;
            // 
            // Label_NombreVeterinario
            // 
            Label_NombreVeterinario.AutoSize = true;
            Label_NombreVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            Label_NombreVeterinario.Location = new Point(758, 330);
            Label_NombreVeterinario.Name = "Label_NombreVeterinario";
            Label_NombreVeterinario.Size = new Size(198, 42);
            Label_NombreVeterinario.TabIndex = 110;
            Label_NombreVeterinario.Text = "Veterinario";
            Label_NombreVeterinario.Visible = false;
            // 
            // label_Estudio
            // 
            label_Estudio.AutoSize = true;
            label_Estudio.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_Estudio.Location = new Point(317, 429);
            label_Estudio.Name = "label_Estudio";
            label_Estudio.Size = new Size(159, 42);
            label_Estudio.TabIndex = 109;
            label_Estudio.Text = "Estudios";
            label_Estudio.Visible = false;
            // 
            // label_IdInforme
            // 
            label_IdInforme.AutoSize = true;
            label_IdInforme.BackColor = SystemColors.Control;
            label_IdInforme.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_IdInforme.ForeColor = SystemColors.ActiveCaptionText;
            label_IdInforme.Location = new Point(317, 233);
            label_IdInforme.Name = "label_IdInforme";
            label_IdInforme.Size = new Size(53, 42);
            label_IdInforme.TabIndex = 103;
            label_IdInforme.Text = "ID";
            label_IdInforme.Visible = false;
            // 
            // checkBox_InformeActivo
            // 
            checkBox_InformeActivo.AutoSize = true;
            checkBox_InformeActivo.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            checkBox_InformeActivo.Location = new Point(932, 470);
            checkBox_InformeActivo.Name = "checkBox_InformeActivo";
            checkBox_InformeActivo.Size = new Size(153, 46);
            checkBox_InformeActivo.TabIndex = 105;
            checkBox_InformeActivo.Text = "Activo";
            checkBox_InformeActivo.UseVisualStyleBackColor = true;
            checkBox_InformeActivo.Visible = false;
            // 
            // label_NombrePaciente
            // 
            label_NombrePaciente.AutoSize = true;
            label_NombrePaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombrePaciente.Location = new Point(567, 233);
            label_NombrePaciente.Name = "label_NombrePaciente";
            label_NombrePaciente.Size = new Size(162, 42);
            label_NombrePaciente.TabIndex = 104;
            label_NombrePaciente.Text = "Paciente";
            label_NombrePaciente.Visible = false;
            // 
            // comboBox_NombrePaciente
            // 
            comboBox_NombrePaciente.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            comboBox_NombrePaciente.FormattingEnabled = true;
            comboBox_NombrePaciente.Location = new Point(567, 278);
            comboBox_NombrePaciente.Name = "comboBox_NombrePaciente";
            comboBox_NombrePaciente.Size = new Size(476, 49);
            comboBox_NombrePaciente.TabIndex = 116;
            // 
            // comboBox_Estudios
            // 
            comboBox_Estudios.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            comboBox_Estudios.FormattingEnabled = true;
            comboBox_Estudios.Location = new Point(317, 474);
            comboBox_Estudios.Name = "comboBox_Estudios";
            comboBox_Estudios.Size = new Size(292, 49);
            comboBox_Estudios.TabIndex = 117;
            // 
            // comboBox_NombreVeterinario
            // 
            comboBox_NombreVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            comboBox_NombreVeterinario.FormattingEnabled = true;
            comboBox_NombreVeterinario.Location = new Point(758, 377);
            comboBox_NombreVeterinario.Name = "comboBox_NombreVeterinario";
            comboBox_NombreVeterinario.Size = new Size(285, 49);
            comboBox_NombreVeterinario.TabIndex = 118;
            // 
            // panelBuscar
            // 
            panelBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelBuscar.Controls.Add(comboBox_BuscarInforme);
            panelBuscar.Controls.Add(labelBuscar);
            panelBuscar.Controls.Add(buttonBuscar);
            panelBuscar.Location = new Point(2, 109);
            panelBuscar.Name = "panelBuscar";
            panelBuscar.Size = new Size(1279, 86);
            panelBuscar.TabIndex = 119;
            // 
            // comboBox_BuscarInforme
            // 
            comboBox_BuscarInforme.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            comboBox_BuscarInforme.FormattingEnabled = true;
            comboBox_BuscarInforme.Location = new Point(231, 19);
            comboBox_BuscarInforme.Name = "comboBox_BuscarInforme";
            comboBox_BuscarInforme.Size = new Size(955, 49);
            comboBox_BuscarInforme.TabIndex = 120;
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
            // groupBoxAcciones
            // 
            groupBoxAcciones.AutoSize = true;
            groupBoxAcciones.Controls.Add(buttonImprimir);
            groupBoxAcciones.Controls.Add(buttonAgregar);
            groupBoxAcciones.Controls.Add(buttonModificar);
            groupBoxAcciones.Location = new Point(4, 283);
            groupBoxAcciones.Name = "groupBoxAcciones";
            groupBoxAcciones.Size = new Size(254, 248);
            groupBoxAcciones.TabIndex = 120;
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
            // groupBoxAcepCan
            // 
            groupBoxAcepCan.AutoSize = true;
            groupBoxAcepCan.Controls.Add(buttonAceptar);
            groupBoxAcepCan.Controls.Add(buttonCancelar);
            groupBoxAcepCan.Enabled = false;
            groupBoxAcepCan.Location = new Point(384, 560);
            groupBoxAcepCan.Name = "groupBoxAcepCan";
            groupBoxAcepCan.Size = new Size(496, 130);
            groupBoxAcepCan.TabIndex = 121;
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
            // textBox_IdInforme
            // 
            textBox_IdInforme.BorderStyle = BorderStyle.FixedSingle;
            textBox_IdInforme.Location = new Point(317, 278);
            textBox_IdInforme.Multiline = true;
            textBox_IdInforme.Name = "textBox_IdInforme";
            textBox_IdInforme.Size = new Size(225, 49);
            textBox_IdInforme.TabIndex = 122;
            // 
            // FormInformes
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 846);
            Controls.Add(textBox_IdInforme);
            Controls.Add(groupBoxAcepCan);
            Controls.Add(groupBoxAcciones);
            Controls.Add(comboBox_NombreVeterinario);
            Controls.Add(comboBox_Estudios);
            Controls.Add(comboBox_NombrePaciente);
            Controls.Add(comboBox_NombreTutor);
            Controls.Add(labelApartado);
            Controls.Add(label_NombreTutor);
            Controls.Add(panelDeco);
            Controls.Add(dateTimePicker_Informe);
            Controls.Add(label_NombrePaciente);
            Controls.Add(label_NacimientoPaciente);
            Controls.Add(checkBox_InformeActivo);
            Controls.Add(Label_NombreVeterinario);
            Controls.Add(label_IdInforme);
            Controls.Add(label_Estudio);
            Controls.Add(panelBuscar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormInformes";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormInformes";
            FormClosing += FormInformes_FormClosing;
            panelDeco.ResumeLayout(false);
            panelDeco.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            panelBuscar.ResumeLayout(false);
            panelBuscar.PerformLayout();
            groupBoxAcciones.ResumeLayout(false);
            groupBoxAcepCan.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panelDeco;
        private Button buttonCerrarInformes;
        private System.Drawing.Printing.PrintDocument printDocumentInforme;
        private PictureBox pictureBoxLogo;
        private Label labelApartado;
        private ComboBox comboBox_NombreTutor;
        private Label label_NombreTutor;
        private DateTimePicker dateTimePicker_Informe;
        private Label label_NacimientoPaciente;
        private Label Label_NombreVeterinario;
        private TextBox textBox_RazaPaciente;
        private Label label_RazaPaciente;
        private TextBox textBox_IdPaciente;
        private Label label_Estudio;
        private Label label_IdInforme;
        private CheckBox checkBox_InformeActivo;
        private Label label_NombrePaciente;
        private ComboBox comboBox_NombrePaciente;
        private ComboBox comboBox_Estudios;
        private ComboBox comboBox_NombreVeterinario;
        private Panel panelBuscar;
        private Label labelBuscar;
        private Button buttonBuscar;
        private ComboBox comboBox_BuscarInforme;
        private GroupBox groupBoxAcciones;
        private Button buttonImprimir;
        private Button buttonAgregar;
        private Button buttonModificar;
        private GroupBox groupBoxAcepCan;
        private Button buttonAceptar;
        private Button buttonCancelar;
        private TextBox textBox_IdInforme;
    }
}