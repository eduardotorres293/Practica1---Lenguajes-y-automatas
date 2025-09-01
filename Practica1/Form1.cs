using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics.Eventing.Reader;

namespace Practica1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void nuevoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            Archivo = null;
            this.Text = "Editor de Texto";
        }

        private void abrirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog Abrir = new OpenFileDialog();
            if (Abrir.ShowDialog() == DialogResult.OK)
            {
                Archivo = Abrir.FileName;
                using (StreamReader Leer = new StreamReader(Archivo))
                {
                    richTextBox1.Text = Leer.ReadToEnd();
                }
                this.Text = Path.GetFileName(Archivo);
            }
        }

        private void guardarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Archivo != null)
            {
                using (StreamWriter Escribir = new StreamWriter(Archivo))
                {
                    Escribir.Write(richTextBox1.Text);
                }
                this.Text = Path.GetFileName(Archivo);
            }
            else
            {
                SaveFileDialog Guardar = new SaveFileDialog();
                if (Guardar.ShowDialog() == DialogResult.OK)
                {
                    Archivo = Guardar.FileName;
                    using (StreamWriter Escribir = new StreamWriter(Archivo))
                    {
                        Escribir.Write(richTextBox1.Text);
                    }
                    this.Text = Path.GetFileName(Archivo);
                }
            }
        }

        private void guardarComoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog Guardar = new SaveFileDialog();
            if (Guardar.ShowDialog() == DialogResult.OK)
            {
                Archivo = Guardar.FileName;
                using (StreamWriter Escribir = new StreamWriter(Archivo))
                {
                    Escribir.Write(richTextBox1.Text);
                }
                this.Text = Path.GetFileName(Archivo);
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
                "¿Estás seguro que deseas salir?",
                "",
                MessageBoxButtons.OKCancel);

            if (Salir == DialogResult.OK)
            {
                Application.Exit();
            }
        }
    }
}
