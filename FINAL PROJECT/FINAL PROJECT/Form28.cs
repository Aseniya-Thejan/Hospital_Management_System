using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace FINAL_PROJECT
{
    public partial class Form28 : Form
    {
        public String Log { get; set; }
        public String logname { get; set; }

        public Form28()
        {
            InitializeComponent();
            
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button4_Click(object sender, EventArgs e)
        {
            Form27 form28=new Form27();
            form28.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            string Dr_id = textBox1.Text;
                con.Open();
                string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + Dr_id + "'";
                SqlCommand c1 = new SqlCommand(cmd, con);
                SqlDataReader rdr = c1.ExecuteReader();
                while (rdr.Read())
                {
                    String p_Name = rdr[2].ToString();
                    textBox2.Text = p_Name;
                }
                con.Close();
                String Day = dateTimePicker1.Value.ToString();
                SqlCommand comm = new SqlCommand("SELECT * FROM Appointments_For_Doctors WHERE Doctor_Id='" + Dr_id + "' AND Date='" + Day + "'", con);
                SqlDataAdapter sd = new SqlDataAdapter(comm);
                DataTable dt = new DataTable();
                sd.Fill(dt);
                dataGridView1.DataSource = dt;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void Form28_Load(object sender, EventArgs e)
        {

        }
    }
}
