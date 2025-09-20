using Microsoft.Data.SqlClient;
using System.Data;
using CapaDatos;

namespace DemoCrudC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
     
        private void btnGet_Click(object sender, EventArgs e)
        {
            var categorias= (new DatosCategoria()).Read();
            dgvDatos.DataSource = categorias;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            (new DatosCategoria()).Create(txtCategoria.Text);
        }
    }
}
