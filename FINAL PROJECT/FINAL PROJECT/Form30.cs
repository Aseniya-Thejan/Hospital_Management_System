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
    public partial class Form30 : Form
    {

        
        public String logname1 { get; set; }
        public String Nm { get; set; }
       

        public Form30()
        {
            InitializeComponent();
            

        }

        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-ON4ENUQG\SQLEXPRESS;Initial Catalog=Hospital_Management_System;Integrated Security=True;Encrypt=False");

         private void button3_Click_1(object sender, EventArgs e)
         {
            String logname2 = textBox1.Text;
            con.Open();
            string cmd = "SELECT * FROM Doctor_Personal_Info WHERE Doc_Username='" + logname2 + "'";
            SqlCommand c = new SqlCommand(cmd, con);
            SqlDataReader rdr = c.ExecuteReader();
            while (rdr.Read())
            {
                string N_Name = rdr[2].ToString();
                textBox2.Text = N_Name;
            }
            con.Close();
            SqlCommand comm = new SqlCommand("SELECT * FROM Availability_Of_Doctors WHERE DR_ID='" + logname2 + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            Form27 form27 = new Form27();
            form27.Show();
            this.Hide();
        }

        private void Form30_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Open();
            String logname2 = textBox1.Text;
            string Name1=textBox2.Text;
            string date = dateTimePicker1.Value.ToString();
            string cmd ="INSERT INTO Availability_Of_Doctors VALUES ('"+date+"','"+logname2+"','"+Name1+"')";
            SqlCommand comm1=new SqlCommand(cmd,con);
            comm1.ExecuteNonQuery();
            con.Close();
            SqlCommand comm = new SqlCommand("SELECT * FROM Availability_Of_Doctors WHERE DR_ID='" + logname2 + "'", con);
            SqlDataAdapter sd = new SqlDataAdapter(comm);
            DataTable dt = new DataTable();
            sd.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
        }

       
    }
}
