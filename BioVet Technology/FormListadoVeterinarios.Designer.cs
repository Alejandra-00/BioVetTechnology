namespace BioVet_Technology
{
    partial class FormListadoVeterinarios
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
            labelApartado = new Label();
            buttonCerrarTutores = new Button();
            buttonCerrar_ListadoVeterinarios = new Button();
            label_Desde = new Label();
            comboBox_Desde = new ComboBox();
            label_Hasta = new Label();
            comboBox_Hasta = new ComboBox();
            buttonImprimir = new Button();
            panelDeco.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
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
            panelDeco.Size = new Size(906, 78);
            panelDeco.TabIndex = 30;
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
            buttonCerrarTutores.Location = new Point(2623, 10);
            buttonCerrarTutores.Name = "buttonCerrarTutores";
            buttonCerrarTutores.Size = new Size(57, 58);
            buttonCerrarTutores.TabIndex = 32;
            buttonCerrarTutores.Text = "X";
            buttonCerrarTutores.UseVisualStyleBackColor = false;
            // 
            // buttonCerrar_ListadoVeterinarios
            // 
            buttonCerrar_ListadoVeterinarios.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonCerrar_ListadoVeterinarios.AutoSize = true;
            buttonCerrar_ListadoVeterinarios.BackColor = Color.MidnightBlue;
            buttonCerrar_ListadoVeterinarios.FlatStyle = FlatStyle.Flat;
            buttonCerrar_ListadoVeterinarios.Font = new Font("Arial Black", 12F, FontStyle.Bold);
            buttonCerrar_ListadoVeterinarios.ForeColor = Color.White;
            buttonCerrar_ListadoVeterinarios.Location = new Point(838, 10);
            buttonCerrar_ListadoVeterinarios.Name = "buttonCerrar_ListadoVeterinarios";
            buttonCerrar_ListadoVeterinarios.Size = new Size(57, 58);
            buttonCerrar_ListadoVeterinarios.TabIndex = 75;
            buttonCerrar_ListadoVeterinarios.Text = "X";
            buttonCerrar_ListadoVeterinarios.UseVisualStyleBackColor = false;
            buttonCerrar_ListadoVeterinarios.Click += buttonCerrar_ListadoVeterinarios_Click;
            // 
            // label_Desde
            // 
            label_Desde.AutoSize = true;
            label_Desde.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_Desde.Location = new Point(95, 161);
            label_Desde.Name = "label_Desde";
            label_Desde.Size = new Size(130, 42);
            label_Desde.TabIndex = 76;
            label_Desde.Text = "DESDE";
            // 
            // comboBox_Desde
            // 
            comboBox_Desde.Enabled = false;
            comboBox_Desde.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            comboBox_Desde.FormattingEnabled = true;
            comboBox_Desde.Location = new Point(231, 158);
            comboBox_Desde.Name = "comboBox_Desde";
            comboBox_Desde.Size = new Size(242, 49);
            comboBox_Desde.TabIndex = 77;
            // 
            // label_Hasta
            // 
            label_Hasta.AutoSize = true;
            label_Hasta.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            label_Hasta.Location = new Point(504, 161);
            label_Hasta.Name = "label_Hasta";
            label_Hasta.Size = new Size(131, 42);
            label_Hasta.TabIndex = 78;
            label_Hasta.Text = "HASTA";
            // 
            // comboBox_Hasta
            // 
            comboBox_Hasta.Enabled = false;
            comboBox_Hasta.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            comboBox_Hasta.FormattingEnabled = true;
            comboBox_Hasta.Location = new Point(641, 158);
            comboBox_Hasta.Name = "comboBox_Hasta";
            comboBox_Hasta.Size = new Size(242, 49);
            comboBox_Hasta.TabIndex = 79;
            // 
            // buttonImprimir
            // 
            buttonImprimir.BackColor = Color.MidnightBlue;
            buttonImprimir.Enabled = false;
            buttonImprimir.Font = new Font("Arial Black", 11F, FontStyle.Bold);
            buttonImprimir.ForeColor = Color.White;
            buttonImprimir.Location = new Point(95, 250);
            buttonImprimir.Name = "buttonImprimir";
            buttonImprimir.Size = new Size(242, 58);
            buttonImprimir.TabIndex = 91;
            buttonImprimir.Text = "IMPRIMIR";
            buttonImprimir.UseVisualStyleBackColor = false;
            // 
            // FormListadoVeterinarios
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(909, 345);
            Controls.Add(buttonImprimir);
            Controls.Add(comboBox_Hasta);
            Controls.Add(label_Hasta);
            Controls.Add(comboBox_Desde);
            Controls.Add(label_Desde);
            Controls.Add(buttonCerrar_ListadoVeterinarios);
            Controls.Add(panelDeco);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormListadoVeterinarios";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormListadoVeterinarios";
            FormClosing += FormListadoVeterinarios_FormClosing;
            panelDeco.ResumeLayout(false);
            panelDeco.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelDeco;
        private PictureBox pictureBoxLogo;
        private Label labelApartado;
        private Button buttonCerrarTutores;
        private Button buttonCerrar_ListadoVeterinarios;
        private Label label_Desde;
        private ComboBox comboBox_Desde;
        private Label label_Hasta;
        private ComboBox comboBox_Hasta;
        private Button buttonImprimir;
    }
}