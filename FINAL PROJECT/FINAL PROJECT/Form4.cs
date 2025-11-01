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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");
        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            string U_name = textBox1.Text;
            string U_pw = textBox2.Text;
            string cmd = "SELECT * FROM Doctor_Login_Info WHERE D_Username='" + U_name + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string Pass = rdr[1].ToString();
                Pass = Pass.Trim();

                if (Pass == U_pw)
                {
                    Form27 form27=new Form27();
                    form27.logname=U_name;
                    form27.Show();
                    this.Hide();
                    Form28 form28 = new Form28();
                    form28.logname = U_name;

                }
                else
                {
                    MessageBox.Show("Login Unsuccessfull");
                }

            }
            con.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
