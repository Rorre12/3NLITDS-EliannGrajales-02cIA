using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLITDS_EliannGrajales_02cIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 🎨 Fondo del formulario
            this.BackColor = Color.FromArgb(240, 248, 255); // azul muy claro

            // 🎨 Label principal (label1)
            label1.Text = "Bienvenido al Sistema IA";
            label1.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(25, 25, 112); // azul oscuro
            label1.BackColor = Color.Transparent;

            // 🎨 TextBox
            textBox1.BackColor = Color.White;
            textBox1.ForeColor = Color.Black;
            textBox1.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            textBox1.BorderStyle = BorderStyle.FixedSingle;

            // 🎨 Botón 1 (Aceptar/Procesar)
            button1.Text = "Procesar";
            button1.BackColor = Color.FromArgb(60, 179, 113); // verde
            button1.ForeColor = Color.White;
            button1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Size = new Size(120, 40);
            button1.Cursor = Cursors.Hand;

            // 🎨 Botón 2 (Salir)
            button2.Text = "Salir";
            button2.BackColor = Color.FromArgb(220, 20, 60); // rojo carmesí
            button2.ForeColor = Color.White;
            button2.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button2.Size = new Size(120, 40);
            button2.Cursor = Cursors.Hand;

            // 🌟 Extra: ToolTips
            ToolTip tooltip = new ToolTip();
            tooltip.SetToolTip(textBox1, "Escribe aquí un dato o mensaje");
            tooltip.SetToolTip(button1, "Haz clic para procesar tu entrada");
            tooltip.SetToolTip(button2, "Haz clic para cerrar la aplicación");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Muestra lo que el usuario escribió en un MessageBox
            MessageBox.Show("Has escrito: " + textBox1.Text, "Procesamiento IA",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); // Cierra la aplicación
        }
    }
}
