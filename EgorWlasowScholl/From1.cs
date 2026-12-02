using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace EgorWlasowScholl
{
    public partial class From1 : Form
    {
        public From1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmStudents_Load(object sender, EventArgs e)

        {
            var con = new SqlConnection( "TrustServerCertificate=True;" +
                                         "Integrated Security=SSPI;" +
                                         "Persist Security Info=False;" +
                                         "Initial Catalog=EgorWlasowSchool;" +
                                         "Data Source=KLABSQLW19S1,49172\r\n");
            

            SqlDataAdapter adapter = new SqlDataAdapter("Select * from Students", con);
            var dt = new DataTable();
            con.Open();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
