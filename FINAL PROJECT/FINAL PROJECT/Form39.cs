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
    public partial class Form39 : Form

    {
        public String logname { get; set; }
        public Form39()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

        private void button22_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
            this.Hide();
        }

        private void Form39_Load(object sender, EventArgs e)
        {
            con.Open();
            string xx = logname;
            string cmd = "SELECT * FROM Patient_Personal_Info WHERE P_Username='" + xx + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string Pass = rdr[2].ToString();
                Pass = Pass.Trim();
                label24.Text = Pass;
                label25.Text = xx;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form43 form = new Form43();
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form40 form = new Form40();
            form.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form41 form = new Form41();
            form.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form40 form40 = new Form40();
            form40.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form41 form = new Form41();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form42 form = new Form42();
            form.Show(); 
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form44 form = new Form44();
            form.Show(); 
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form43 form43 = new Form43();
            form43.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form42 form42=new Form42();
            form42.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Form44 form44 = new Form44();
            form44.Show(); 
            this.Hide();
        }
    }
}
