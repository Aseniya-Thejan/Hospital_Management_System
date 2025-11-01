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

namespace FINAL_PROJECT
{
    public partial class Form27 : Form
    {
        

        public String logname { get; set; }

        public Form27()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button22_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void Form27_Load(object sender, EventArgs e)
        {
            con.Open();
            string xx = logname;
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + xx + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string Pass = rdr[2].ToString();
                Pass = Pass.Trim();
                string Pass1 = "DR. " + Pass;
                label24.Text = Pass1;
                label25.Text = xx;
            }
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form28 form28=new Form28();
            form28.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form28 form28 = new Form28();
            form28.Log = logname;
            form28.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form29 form29 = new Form29();
            form29.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
          
                Form30 form30 = new Form30();
                form30.logname1 = logname;
                form30.Show();
                this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form29 form29 = new Form29();
            form29.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form30 form30 = new Form30();
            form30.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form31 form31 = new Form31();
            form31.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form31 form31=new Form31(); 
            form31.Show();
            this.Hide();
        }
    }
}
