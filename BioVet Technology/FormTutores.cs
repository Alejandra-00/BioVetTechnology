using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BioVet_Technology
{
    public partial class FormTutores : Form
    {
        public FormTutores(string apartado)
        {
            InitializeComponent();

            // Centra esta ventana tomando como referencia el formulario que la invocó
            this.StartPosition = FormStartPosition.CenterScreen;

            labelApartado.Text = apartado;

            Ultimo();
        }

        private void buttonCerrarTutores_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cargarDatosTutor(Tutores tutor)
        {
            textBox_IdTutor.Text = tutor.Id.ToString();
            textBox_NombreTutor.Text = tutor.Nombre;
            textBox_TelefonoTutor.Text = tutor.Telefono;
            textBox_MailTutor.Text = tutor.Mail;
            checkBox_TutorActivo.Checked = tutor.Activo == "1";
        }

        private void mostrarCampos()
        {
            label_IdTutor.Visible = true;
            label_IdTutor.BringToFront();

            textBox_IdTutor.Visible = true;
            textBox_IdTutor.BringToFront();

            label_NombreTutor.Visible = true;
            label_NombreTutor.BringToFront();

            textBox_NombreTutor.Visible = true;
            textBox_NombreTutor.BringToFront();

            label_MailTutor.Visible = true;
            label_MailTutor.BringToFront();

            textBox_MailTutor.Visible = true;
            textBox_MailTutor.BringToFront();

            label_TelefonoTutor.Visible = true;
            label_TelefonoTutor.BringToFront();

            textBox_TelefonoTutor.Visible = true;
            textBox_TelefonoTutor.BringToFront();

            checkBox_TutorActivo.Visible = true;
            checkBox_TutorActivo.BringToFront();
        }

        private void activarCampos()
        {
            textBox_MailTutor.Enabled = true;
            textBox_NombreTutor.Enabled = true;
            textBox_TelefonoTutor.Enabled = true;
            checkBox_TutorActivo.Enabled = true;
        }

        private void desactivarCampos()
        {
            textBox_IdTutor.Enabled = false;
            textBox_MailTutor.Enabled = false;
            textBox_NombreTutor.Enabled = false;
            textBox_TelefonoTutor.Enabled = false;
            checkBox_TutorActivo.Enabled = false;
        }

        private void limpiarCampos()
        {
            textBox_IdTutor.Clear();
            textBox_MailTutor.Clear();
            textBox_NombreTutor.Clear();
            textBox_TelefonoTutor.Clear();
            checkBox_TutorActivo.Checked = true;
        }

        private void EstadoInicial()
        {
            // Mostrar ultimo tutor.
            Ultimo();

            //Ocultar, desactivar y limpiar botón de aceptar/cancelar.
            groupBoxAcepCan.Visible = false;
            groupBoxAcepCan.Enabled = false;
            groupBoxAcepCan.Text = "";

            // Limpiar, mostrar y activar barra de búsqueda.
            panelBuscar.Visible = true;
            panelBuscar.Enabled = true;

            textBox_BuscarTutor.Clear();
            textBox_BuscarTutor.Focus();
            listBox_SelectTutores.Visible = false;

            // Mostrar y activar acciones principales.
            groupBoxAcciones.Visible = true;
            groupBoxAcciones.Enabled = true;
        }

        private void FormTutores_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Evalúa si el intento de cierre fue iniciado directamente por el usuario
            if (e.CloseReason == CloseReason.UserClosing)
            {
                // Despliega una ventana emergente de confirmación con botones 'Sí' y 'No' e icono de pregunta.
                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro de que desea salir?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                // Si el usuario selecciona "No", cancela el evento de cierre dejando el formulario abierto.
                if (resultado == DialogResult.No)
                {
                    e.Cancel = true; // Cancela el cierre si elige "No"
                }
            }
        }

        private void Ultimo()
        {
            Tutores tutor = Tutores.UltimoTutor();

            if (tutor != null)
            {
                mostrarCampos();
                desactivarCampos();
                cargarDatosTutor(tutor);
            }
        }

        private void LlenarListBox()
        {
            listBox_SelectTutores.Items.Clear();

            foreach (Tutores tutor in Tutores.Diccionario.Values)
            {
                listBox_SelectTutores.Items.Add(tutor);
            }

            textBox_BuscarTutor.Focus();
        }

        //Buscar Tutores
        private void textBox_BuscarTutor_TextChanged(object sender, EventArgs e)
        {
            string texto = textBox_BuscarTutor.Text.Trim();

            if (string.IsNullOrWhiteSpace(texto))
            {
                listBox_SelectTutores.Visible = false;
                listBox_SelectTutores.ClearSelected();

                if (!string.IsNullOrWhiteSpace(textBox_IdTutor.Text))
                {
                    mostrarCampos(); // Vuelve a traer los campos adelante del panel
                    groupBoxAcciones.Visible = true;
                    groupBoxAcciones.BringToFront();
                }
            }
            else
            {
                panelBuscar.BringToFront();
                listBox_SelectTutores.Visible = true;

                listBox_SelectTutores.BringToFront();
                listBox_SelectTutores.SelectedIndex = Tutores.Buscar(texto);
            }
        }

        private void textBox_BuscarTutor_KeyDown(object sender, KeyEventArgs e)
        {
            // Si la tecla presionada es Enter y el elemento seleccionado es un Tutor se crea la variable.
            if (e.KeyCode == Keys.Enter && listBox_SelectTutores.SelectedItem is Tutores tutorSeleccionado)
            {
                e.SuppressKeyPress = true; 

                // Completa el correo en la barra de búsqueda
                textBox_BuscarTutor.Text = tutorSeleccionado.Nombre;
                textBox_BuscarTutor.Select(textBox_BuscarTutor.Text.Length, 0);

                // Oculta la lista y muestra los datos del tutor directamente
                listBox_SelectTutores.Visible = false;
                mostrarCampos();
                desactivarCampos();
                cargarDatosTutor(tutorSeleccionado);

                groupBoxAcciones.Visible = true;
                groupBoxAcciones.BringToFront();
            }
            // Pregunta si la tecla fue una de las flechas para subir o bajar y si hay items en el listbox.
            else if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.Up) && listBox_SelectTutores.Items.Count > 0)
            {
                e.SuppressKeyPress = true;

                // Calcula el indice, si sube, resta 1, si baja, suma 1.
                int nuevoIndice = listBox_SelectTutores.SelectedIndex + (e.KeyCode == Keys.Down ? 1 : -1);

                // Pregunta si el nuevo indice es mayor o igual a 0 y si es menor a la cantidad de items.
                if (nuevoIndice >= 0 && nuevoIndice < listBox_SelectTutores.Items.Count)
                {
                    listBox_SelectTutores.SelectedIndex = nuevoIndice;
                }
            }
        }

        private void listBox_SelectTutores_Click(object sender, EventArgs e)
        {
            if (listBox_SelectTutores.SelectedItem is Tutores tutorSeleccionado)
            {
                // Completa el correo en la barra de búsqueda
                textBox_BuscarTutor.Text = tutorSeleccionado.Nombre;
                textBox_BuscarTutor.Select(textBox_BuscarTutor.Text.Length, 0);

                // Oculta la lista y muestra los datos del tutor directamente
                listBox_SelectTutores.Visible = false;
                mostrarCampos();
                desactivarCampos();
                cargarDatosTutor(tutorSeleccionado);

                groupBoxAcciones.Visible = true;
                groupBoxAcciones.BringToFront();
            }
        }

        // Agregar Tutor
        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            groupBoxAcepCan.Text = "AGREGAR";

            //Mostrar y activar textbox.
            mostrarCampos();
            activarCampos();

            textBox_IdTutor.Visible = false;
            textBox_IdTutor.Enabled = false;
            label_IdTutor.Visible = false;

            checkBox_TutorActivo.Checked = true; // Predeterminado para cada tutor nuevo.

            // Ocultar y desactivar acciones principales.
            groupBoxAcciones.Visible = false;
            groupBoxAcciones.Enabled = false;

            //Ocultar y desactivar barra de búsqueda.
            panelBuscar.Visible = false;
            panelBuscar.Enabled = false;

            // Mostrar y activar botones aceptar/cancelar.
            groupBoxAcepCan.Visible = true;
            groupBoxAcepCan.Enabled = true;

            // Limpiar campos.
            limpiarCampos();

            //Fijar foco en el primer campo visible.
            textBox_NombreTutor.Focus();
        }

        // Modificar Tutor
        private void buttonModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_IdTutor.Text))
                return;

            groupBoxAcepCan.Text = "MODIFICAR";

            // Desactivar y ocultar acciones principales.
            groupBoxAcciones.Visible = false;
            groupBoxAcciones.Enabled = false;

            // Ocultar y desactivar barra de búsqueda.
            panelBuscar.Visible = false;
            panelBuscar.Enabled = false;

            // Activar campos de detalles, excepto el id.
            activarCampos();
            textBox_IdTutor.Enabled = false; // Desactivar para evitar cambios.

            // Mostrar y activar botones de aceptar/cancelar.
            groupBoxAcepCan.Visible = true;
            groupBoxAcepCan.Enabled = true;

            // Fijar foco en el primer campo visible.
            textBox_NombreTutor.Focus();
        }

        // Botón aceptar
        private void buttonAceptar_Click(object sender, EventArgs e)
        {
            if (groupBoxAcepCan.Text == "AGREGAR")
            {
                if (camposVacios())
                {
                    Tutores objeto = new Tutores(); // Crea una nueva instancia de la clase Tutores para almacenar los datos ingresados por el usuario
                    objeto.Nombre = textBox_NombreTutor.Text;  // Asigna el valor del campo de texto al objeto
                    objeto.Telefono = textBox_TelefonoTutor.Text;
                    objeto.Mail = textBox_MailTutor.Text;
                    objeto.Activo = checkBox_TutorActivo.Checked ? "1" : "0"; // Adaptado al formato "1" / "0"

                    Tutores.Guardar(objeto); // Llama al método Guardar de la clase Tutores para intentar guardar el objeto
                    EstadoInicial();
                }
            }
            else if (groupBoxAcepCan.Text == "MODIFICAR")
            {
                if (camposVacios())
                {
                    int idTutor = int.Parse(textBox_IdTutor.Text);
                    Tutores objeto = Tutores.Diccionario[idTutor];

                    objeto.Nombre = textBox_NombreTutor.Text;
                    objeto.Telefono = textBox_TelefonoTutor.Text;
                    objeto.Mail = textBox_MailTutor.Text;
                    objeto.Activo = checkBox_TutorActivo.Checked ? "1" : "0";

                    Tutores.Modificar(objeto);
                    EstadoInicial();
                }
            }
        }

        // Botón cancelar
        private void buttonCancelar_Click(object sender, EventArgs e)
        {
            EstadoInicial();
        }

        // Función para campos vacíos
        private bool camposVacios()
        {
            if (string.IsNullOrWhiteSpace(textBox_NombreTutor.Text) ||  // Verifica si los campos de texto están vacíos o contienen solo espacios en blanco
               string.IsNullOrWhiteSpace(textBox_TelefonoTutor.Text) ||
               string.IsNullOrWhiteSpace(textBox_MailTutor.Text))
            {
                MessageBox.Show("Rellená todos los campos, son obligatorios.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_NombreTutor.Focus();
                return false;
            }

            if (textBox_TelefonoTutor.Text.Length != 10) // Verifica que el teléfono tenga los 10 dígitos más el espacio
            {
                MessageBox.Show("El teléfono debe tener 10 dígitos (ej: 2262667587).",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_TelefonoTutor.Focus();
                return false;
            }

            return true;
        }

        private void textBox_NombreTutor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Evita el sonido de "ding" al presionar Enter
                textBox_MailTutor.Focus(); // Mueve el foco al siguiente campo
            }
        }

        private void textBox_TelefonoTutor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                groupBoxAcepCan.Focus();
            }
        }

        private void textBox_MailTutor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                textBox_TelefonoTutor.Focus();
            }
        }

        private void textBox_TelefonoTutor_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Evita que se ingrese un carácter no numérico
            }
        }

        private void FormTutores_Load(object sender, EventArgs e)
        {
            LlenarListBox();

            //Suscribirnos al evento que actualiza el diccionario y al invocar el evento refresca el listbox.
            Tutores.EdiccionarioActualizado += LlenarListBox;
        }

        private void buttonImprimir_Click(object sender, EventArgs e)
        {
            PrintDialog printDialog = new PrintDialog(); // Crea una instancia del cuadro de diálogo de impresión

            if (printDialog.ShowDialog() == DialogResult.OK)  // Muestra el cuadro de diálogo y verifica si el usuario hizo clic en "Aceptar"
            {
                printDocument1.PrinterSettings = printDialog.PrinterSettings; // Asigna la configuración de la impresora seleccionada al objeto PrintDocument
                printDocument1.Print(); // Inicia el proceso de impresión, lo que desencadena el evento PrintPage
            }
        }

        private void printDocument1_PrintPage_1(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Font fuenteCabecera = new Font("Arial", 9, FontStyle.Bold); // instancia de la fuente para el encabezado
            Font fuenteNegrita = new Font("Arial", 9, FontStyle.Bold); // instancia de la fuente para texto en negrita
            Font fuenteNormal = new Font("Arial", 8.5f, FontStyle.Regular); // instancia de la fuente para texto normal

            int v_columna = 35; // Coordenada X inicial para la columna de texto
            int v_fila = 35;  // Coordenada Y inicial para la fila de texto
            int interlineado = 18; // Espacio entre líneas de texto

            e.Graphics.FillRectangle(Brushes.MidnightBlue, 25, 25, 340, 28); 

           
            e.Graphics.DrawRectangle(Pens.MidnightBlue, 25, 25, 340, 145);

            e.Graphics.DrawString("LABORATORIO VETERINARIO SUDESTE", fuenteCabecera, Brushes.White, v_columna, v_fila);

            // Línea divisoria
            v_fila += 18;
            e.Graphics.DrawLine(Pens.MidnightBlue, 25, v_fila, 365, v_fila); // Dibuja una línea horizontal desde el borde izquierdo (25) hasta el borde derecho (365) a la altura de v_fila

            v_fila += 8;
            e.Graphics.DrawString("Tutor: " + textBox_NombreTutor.Text, fuenteNormal, Brushes.Black, v_columna, v_fila); // Dibuja el nombre del tutor en negrita a la altura de v_fila

            v_fila += interlineado;
            e.Graphics.DrawString("Tel: " + textBox_TelefonoTutor.Text, fuenteNormal, Brushes.Black, v_columna, v_fila);

            v_fila += interlineado;
            e.Graphics.DrawString("Mail: " + textBox_MailTutor.Text, fuenteNormal, Brushes.Black, v_columna, v_fila);

            v_fila += interlineado;
           e.Graphics.DrawString(DateTime.Now.ToString("dd/MM/yyyy"), fuenteNormal, Brushes.DimGray, v_columna, v_fila);

            e.HasMorePages = false; // hasmorepages = false indica que no hay más páginas para imprimir, por lo que la impresión se detendrá después de esta página
        }
    }
}