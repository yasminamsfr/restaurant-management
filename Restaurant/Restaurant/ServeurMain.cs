using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Restaurant
{

    public partial class ServeurMain : Form
    {
        SqlConnection cnx = new SqlConnection(@"Server=.\SQLEXPRESS;DataBase=Restaurant;Integrated Security=true;");
        SqlCommand cmd;
        SqlDataAdapter da;
        SqlDataReader rd;
        DataTable dt;
        DataSet ds = new DataSet();
        public ServeurMain()
        {

            InitializeComponent();

            label1.BackColor = Color.Transparent;
            label2.BackColor = Color.Transparent;
            label3.BackColor = Color.Transparent;
            label4.BackColor = Color.Transparent;
            label5.BackColor = Color.Transparent;
            label6.BackColor = Color.Transparent;
            textBox1.Hide();
            textBox2.Hide();
            textBox3.Hide();
            dataGridView1.Hide();
            label1.Hide();
            label2.Hide();
            label3.Hide();
            label4.Hide();
            label5.Hide();
            label6.Hide();
            button4.Hide();
            button5.Hide();
            panel1.Hide();
            panel2.Hide();
            panel3.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand("select sum(Qte*PrixPlate) from QteReservee Q,Plate P where Q.codePlat=P.codePlat and Q.CodeRes= " + textBox1.Text, cnx);
            cnx.Open();
            rd = cmd.ExecuteReader();
            rd.Read();
            textBox2.Text = rd[0].ToString();
            cnx.Close();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("delete from reservation where CodeRes='" + textBox3.Text + "'", cnx);
                cnx.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("supprime reussie !!", "delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "delete", MessageBoxButtons.OK, MessageBoxIcon.Information); }
            finally
            {
                cnx.Close();
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Hide();
            dataGridView1.Hide();
            label3.Hide();
            label4.Hide();
            label6.Hide();
            button5.Hide();
            panel2.Hide();
            panel3.Hide();
            panel1.Show();
            label5.Show();
            textBox1.Show();
            textBox2.Show();
            label1.Show();
            label2.Show();
            button4.Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            Form1 F1 = new Form1();
            this.Hide();
            F1.ShowDialog();
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            dataGridView1.ClearSelection();
            textBox1.Hide();
            textBox2.Hide();
            textBox3.Hide();
            label1.Hide();
            label2.Hide();
            label3.Hide();
            label4.Hide();
            label5.Hide();
            label6.Hide();
            button4.Hide();
            button5.Hide();
            panel1.Hide();
            panel3.Hide();
            panel2.Show();
            dataGridView1.Show();
            cmd = new SqlCommand("reser_serveur", cnx);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlParameter[] param = new SqlParameter[1];
            param[0] = new SqlParameter("Log", SqlDbType.VarChar);
            param[0].Value = this.Text;
            cmd.Parameters.AddRa­nge(param);
            cnx.Open();
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("select * from Te", cnx);
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            cmd = new SqlCommand("Drop table Te", cnx);
            cmd.ExecuteNonQuery();
            cnx.Close();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            textBox3.Text = "";
            textBox1.Hide();
            textBox2.Hide();
            dataGridView1.Hide();
            label1.Hide();
            label2.Hide();
            label4.Hide();
            label5.Hide();
            button4.Hide();
            panel1.Hide();
            panel2.Hide();
            panel3.Show();
            label3.Show();
            label6.Show();
            textBox3.Show();
            button5.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            LoginServeur LS = new LoginServeur();
            this.Hide();
            LS.ShowDialog();
            this.Close();
        }
    }
}
