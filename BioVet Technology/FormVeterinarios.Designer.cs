namespace BioVet_Technology
{
    partial class FormVeterinarios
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
            buttonCerrarVeterinarios = new Button();
            pictureBoxLogo = new PictureBox();
            labelApartado = new Label();
            textBox_TelefonoVeterinario = new TextBox();
            label_TelefonoVeterinario = new Label();
            textBox_MailVeterinario = new TextBox();
            textBox_IdVeterinario = new TextBox();
            label_NombreVeterinario = new Label();
            label_MailVeterinario = new Label();
            checkBox_VeterinarioActivo = new CheckBox();
            label_IdVeterinario = new Label();
            textBox_NombreVeterinario = new TextBox();
            groupBoxAcepCan = new GroupBox();
            buttonAceptar = new Button();
            buttonCancelar = new Button();
            groupBoxAcciones = new GroupBox();
            buttonImprimir = new Button();
            buttonAgregar = new Button();
            buttonModificar = new Button();
            panelBuscar = new Panel();
            labelBuscar = new Label();
            buttonBuscar = new Button();
            textBox_BuscarVeterinario = new TextBox();
            listBox_SelectVeterinarios = new ListBox();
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
            panelDeco.Controls.Add(buttonCerrarVeterinarios);
            panelDeco.Controls.Add(pictureBoxLogo);
            panelDeco.Controls.Add(labelApartado);
            panelDeco.Location = new Point(2, 2);
            panelDeco.Name = "panelDeco";
            panelDeco.Size = new Size(1279, 78);
            panelDeco.TabIndex = 81;
            // 
            // buttonCerrarVeterinarios
            // 
            buttonCerrarVeterinarios.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCerrarVeterinarios.AutoSize = true;
            buttonCerrarVeterinarios.BackColor = Color.Transparent;
            buttonCerrarVeterinarios.FlatStyle = FlatStyle.Flat;
            buttonCerrarVeterinarios.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonCerrarVeterinarios.ForeColor = Color.White;
            buttonCerrarVeterinarios.Location = new Point(1209, 10);
            buttonCerrarVeterinarios.Name = "buttonCerrarVeterinarios";
            buttonCerrarVeterinarios.Size = new Size(57, 58);
            buttonCerrarVeterinarios.TabIndex = 93;
            buttonCerrarVeterinarios.Text = "X";
            buttonCerrarVeterinarios.UseVisualStyleBackColor = false;
            buttonCerrarVeterinarios.Click += buttonCerrarVeterinarios_Click_1;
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
            // textBox_TelefonoVeterinario
            // 
            textBox_TelefonoVeterinario.BackColor = Color.White;
            textBox_TelefonoVeterinario.BorderStyle = BorderStyle.FixedSingle;
            textBox_TelefonoVeterinario.Enabled = false;
            textBox_TelefonoVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_TelefonoVeterinario.ForeColor = Color.Black;
            textBox_TelefonoVeterinario.Location = new Point(506, 443);
            textBox_TelefonoVeterinario.Margin = new Padding(2);
            textBox_TelefonoVeterinario.MaxLength = 10;
            textBox_TelefonoVeterinario.Multiline = true;
            textBox_TelefonoVeterinario.Name = "textBox_TelefonoVeterinario";
            textBox_TelefonoVeterinario.Size = new Size(391, 50);
            textBox_TelefonoVeterinario.TabIndex = 97;
            // 
            // label_TelefonoVeterinario
            // 
            label_TelefonoVeterinario.AutoSize = true;
            label_TelefonoVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_TelefonoVeterinario.Location = new Point(314, 448);
            label_TelefonoVeterinario.Name = "label_TelefonoVeterinario";
            label_TelefonoVeterinario.Size = new Size(159, 42);
            label_TelefonoVeterinario.TabIndex = 98;
            label_TelefonoVeterinario.Text = "Teléfono";
            // 
            // textBox_MailVeterinario
            // 
            textBox_MailVeterinario.BackColor = Color.White;
            textBox_MailVeterinario.BorderStyle = BorderStyle.FixedSingle;
            textBox_MailVeterinario.CharacterCasing = CharacterCasing.Lower;
            textBox_MailVeterinario.Enabled = false;
            textBox_MailVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_MailVeterinario.ForeColor = Color.Black;
            textBox_MailVeterinario.Location = new Point(506, 388);
            textBox_MailVeterinario.Margin = new Padding(2);
            textBox_MailVeterinario.Multiline = true;
            textBox_MailVeterinario.Name = "textBox_MailVeterinario";
            textBox_MailVeterinario.Size = new Size(391, 50);
            textBox_MailVeterinario.TabIndex = 87;
            // 
            // textBox_IdVeterinario
            // 
            textBox_IdVeterinario.BackColor = Color.White;
            textBox_IdVeterinario.BorderStyle = BorderStyle.FixedSingle;
            textBox_IdVeterinario.Enabled = false;
            textBox_IdVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_IdVeterinario.ForeColor = Color.Black;
            textBox_IdVeterinario.Location = new Point(506, 278);
            textBox_IdVeterinario.Multiline = true;
            textBox_IdVeterinario.Name = "textBox_IdVeterinario";
            textBox_IdVeterinario.Size = new Size(222, 50);
            textBox_IdVeterinario.TabIndex = 92;
            // 
            // label_NombreVeterinario
            // 
            label_NombreVeterinario.AutoSize = true;
            label_NombreVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_NombreVeterinario.Location = new Point(314, 337);
            label_NombreVeterinario.Name = "label_NombreVeterinario";
            label_NombreVeterinario.Size = new Size(146, 42);
            label_NombreVeterinario.TabIndex = 95;
            label_NombreVeterinario.Text = "Nombre";
            // 
            // label_MailVeterinario
            // 
            label_MailVeterinario.AutoSize = true;
            label_MailVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_MailVeterinario.Location = new Point(314, 393);
            label_MailVeterinario.Name = "label_MailVeterinario";
            label_MailVeterinario.Size = new Size(86, 42);
            label_MailVeterinario.TabIndex = 100;
            label_MailVeterinario.Text = "Mail";
            // 
            // checkBox_VeterinarioActivo
            // 
            checkBox_VeterinarioActivo.AutoSize = true;
            checkBox_VeterinarioActivo.Checked = true;
            checkBox_VeterinarioActivo.CheckState = CheckState.Checked;
            checkBox_VeterinarioActivo.Enabled = false;
            checkBox_VeterinarioActivo.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            checkBox_VeterinarioActivo.Location = new Point(506, 497);
            checkBox_VeterinarioActivo.Name = "checkBox_VeterinarioActivo";
            checkBox_VeterinarioActivo.Size = new Size(153, 46);
            checkBox_VeterinarioActivo.TabIndex = 96;
            checkBox_VeterinarioActivo.Text = "Activo";
            checkBox_VeterinarioActivo.UseVisualStyleBackColor = true;
            // 
            // label_IdVeterinario
            // 
            label_IdVeterinario.AutoSize = true;
            label_IdVeterinario.BackColor = SystemColors.Control;
            label_IdVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_IdVeterinario.ForeColor = SystemColors.ActiveCaptionText;
            label_IdVeterinario.Location = new Point(314, 283);
            label_IdVeterinario.Name = "label_IdVeterinario";
            label_IdVeterinario.Size = new Size(53, 42);
            label_IdVeterinario.TabIndex = 94;
            label_IdVeterinario.Text = "ID";
            // 
            // textBox_NombreVeterinario
            // 
            textBox_NombreVeterinario.BackColor = Color.White;
            textBox_NombreVeterinario.BorderStyle = BorderStyle.FixedSingle;
            textBox_NombreVeterinario.Enabled = false;
            textBox_NombreVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_NombreVeterinario.ForeColor = Color.Black;
            textBox_NombreVeterinario.Location = new Point(506, 332);
            textBox_NombreVeterinario.Multiline = true;
            textBox_NombreVeterinario.Name = "textBox_NombreVeterinario";
            textBox_NombreVeterinario.Size = new Size(561, 50);
            textBox_NombreVeterinario.TabIndex = 81;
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
            groupBoxAcepCan.TabIndex = 91;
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
            // groupBoxAcciones
            // 
            groupBoxAcciones.AutoSize = true;
            groupBoxAcciones.Controls.Add(buttonImprimir);
            groupBoxAcciones.Controls.Add(buttonAgregar);
            groupBoxAcciones.Controls.Add(buttonModificar);
            groupBoxAcciones.Location = new Point(4, 283);
            groupBoxAcciones.Name = "groupBoxAcciones";
            groupBoxAcciones.Size = new Size(254, 248);
            groupBoxAcciones.TabIndex = 89;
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
            // panelBuscar
            // 
            panelBuscar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            panelBuscar.Controls.Add(labelBuscar);
            panelBuscar.Controls.Add(buttonBuscar);
            panelBuscar.Controls.Add(textBox_BuscarVeterinario);
            panelBuscar.Controls.Add(listBox_SelectVeterinarios);
            panelBuscar.Location = new Point(2, 109);
            panelBuscar.Name = "panelBuscar";
            panelBuscar.Size = new Size(1279, 476);
            panelBuscar.TabIndex = 90;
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
            // textBox_BuscarVeterinario
            // 
            textBox_BuscarVeterinario.CharacterCasing = CharacterCasing.Upper;
            textBox_BuscarVeterinario.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            textBox_BuscarVeterinario.Location = new Point(231, 19);
            textBox_BuscarVeterinario.Multiline = true;
            textBox_BuscarVeterinario.Name = "textBox_BuscarVeterinario";
            textBox_BuscarVeterinario.Size = new Size(955, 58);
            textBox_BuscarVeterinario.TabIndex = 30;
            // 
            // listBox_SelectVeterinarios
            // 
            listBox_SelectVeterinarios.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            listBox_SelectVeterinarios.FormattingEnabled = true;
            listBox_SelectVeterinarios.Location = new Point(231, 78);
            listBox_SelectVeterinarios.Name = "listBox_SelectVeterinarios";
            listBox_SelectVeterinarios.ScrollAlwaysVisible = true;
            listBox_SelectVeterinarios.Size = new Size(955, 373);
            listBox_SelectVeterinarios.TabIndex = 31;
            listBox_SelectVeterinarios.Visible = false;
            // 
            // FormVeterinarios
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 846);
            Controls.Add(textBox_TelefonoVeterinario);
            Controls.Add(label_TelefonoVeterinario);
            Controls.Add(textBox_MailVeterinario);
            Controls.Add(textBox_IdVeterinario);
            Controls.Add(label_NombreVeterinario);
            Controls.Add(label_MailVeterinario);
            Controls.Add(checkBox_VeterinarioActivo);
            Controls.Add(label_IdVeterinario);
            Controls.Add(textBox_NombreVeterinario);
            Controls.Add(groupBoxAcepCan);
            Controls.Add(groupBoxAcciones);
            Controls.Add(panelBuscar);
            Controls.Add(panelDeco);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormVeterinarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormVeterinarios";
            FormClosing += FormVeterinarios_FormClosing;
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
        private PictureBox pictureBoxLogo;
        private Label labelApartado;
        private Button buttonCerrarVeterinarios;
        private TextBox textBox_TelefonoVeterinario;
        private Label label_TelefonoVeterinario;
        private TextBox textBox_MailVeterinario;
        private TextBox textBox_IdVeterinario;
        private Label label_NombreVeterinario;
        private Label label_MailVeterinario;
        private CheckBox checkBox_VeterinarioActivo;
        private Label label_IdVeterinario;
        private TextBox textBox_NombreVeterinario;
        private GroupBox groupBoxAcepCan;
        private Button buttonAceptar;
        private Button buttonCancelar;
        private GroupBox groupBoxAcciones;
        private Button buttonImprimir;
        private Button buttonAgregar;
        private Button buttonModificar;
        private Panel panelBuscar;
        private Label labelBuscar;
        private Button buttonBuscar;
        private TextBox textBox_BuscarVeterinario;
        private ListBox listBox_SelectVeterinarios;
    }
}