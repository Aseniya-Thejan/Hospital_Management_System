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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");
        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string U_name = textBox1.Text;
            string U_pw = textBox2.Text;
            string cmd = "SELECT * FROM Patient_Login_Info WHERE P_Username='" + U_name + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string Pass = rdr[1].ToString();
                Pass = Pass.Trim();

                if (Pass == U_pw)
                {
                    Form39 form=new Form39();
                    form.logname = U_name;
                    form.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Login Unsuccessfull");
                }

            }
            con.Close();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Form49 form49 = new Form49();
            form49.Show();
            this.Hide();
        }
    }
}
