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

namespace exem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static void WriteReaderData(DbDataReader reader)
        {
            while (reader. Read())
            {
                string row = null;
                for (int i = 0; i < reader.FieldCount;  i++)
                {
                    row += reader.GetName(i) + ";" + reader[i] + " ";
                }
                MessageBox.Show(row);
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(Program.conStr))
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Select * FROM cash", con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string row =null;
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row += reader.GetName(i) + ":" + reader[i] + " ";
                        }
                        listBox1.Items.Add(row);
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(Program.conStr))
            {
                string name = textBox1.Text;
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT SUM(amount) as total_sum from cash where date = " + name, con);
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string row = null;
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            row += reader.GetName(i) + ":" + reader[i] + " ";
                        }
                        listBox1.Items.Add(row);
                    }
                }
            }   

        }
    }
}
