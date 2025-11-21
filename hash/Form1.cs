using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hash
{
    public partial class Form1 : Form
    {
        TablaHash tabla = new TablaHash(10);
        BindingList<Persona> listaVisual = new BindingList<Persona>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            int edad = int.Parse(txtEdad.Text);
            Persona nueva = new Persona(nombre, edad);

            tabla.Insertar(nueva);         // Inserta en la tabla hash
            listaVisual.Add(nueva);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text;
            var persona = tabla.Buscar(nombre);
            MessageBox.Show(persona != null ? persona.ToString() : "No encontrada.");
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            txtResultado.Text = tabla.Mostrar();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = listaVisual;
        }
    }
}
