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

namespace Restaurant
{
    public partial class Tables : Form
    {
        SqlConnection cn = new SqlConnection(@"Server=.\SQLEXPRESS; DataBase=Restaurant; integrated Security=true");
        SqlDataAdapter Da;
        SqlCommand cmd;
        SqlDataReader Dr;
        SqlCommandBuilder cmdb;
        DataTable Dt = new DataTable();
        DataSet ds = new DataSet();


        public Tables()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (Numtabajttxt.Text == "" || NbrPlaceajttxt.Text == "")
                MessageBox.Show("Remplir tous les champs", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    Da = new SqlDataAdapter("Select * from tablee", cn);
                    cmdb = new SqlCommandBuilder(Da);
                    Da.Fill(ds, "Table");
                    DataRow r = ds.Tables["Table"].NewRow();
                    r[0] = Numtabajttxt.Text;
                    r[1] = NbrPlaceajttxt.Text;

                    ds.Tables["Table"].Rows.Add(r);
                    Da.Update(ds, "Table");
                    MessageBox.Show("La Table a été bien ajouté !", "Add State", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error : " + ex.Message, "Add State", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (SearchText.Text == "")
                MessageBox.Show("Entrez des données valide ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                cmd = new SqlCommand("Select * from tablee where NumTablee = " + SearchText.Text, cn);
                cn.Open();
                Dr = cmd.ExecuteReader();
                while (Dr.Read())
                {
                    NumTM.Text = Dr[0].ToString();
                    nbrTM.Text = Dr[1].ToString();
                }
                Dr.Close();
                cn.Close();
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("Update tablee set NumTablee = " + NumTM.Text + ",NbrPlaceTablee = " + nbrTM.Text + "Where NumTablee = " + SearchText.Text, cn);
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("La Table a été bien Modifié !", "Update State", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Remplir tous les champs ou entrez des données valide ", "Update State", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
        }

        private void Tables_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (Deletetxt.Text == "")
                MessageBox.Show("Entrer des données valide", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    cmd = new SqlCommand("Delete from tablee where Numtablee = " + Deletetxt.Text, cn);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("La Table a été bien Supprimé !", "Delete State", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error : " + ex.Message, "Delete State", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    cn.Close();
                }
            }
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            LoginAdmin LA = new LoginAdmin();
            this.Hide();
            LA.ShowDialog();
            this.Close();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            Form1 F1 = new Form1();
            this.Hide();
            F1.ShowDialog();
            this.Close();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            AdminMain AM = new AdminMain();
            this.Hide();
            AM.ShowDialog();
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            dataGridView1.Size = new Size(353, 314);
            Dt.Clear();
            Da = new SqlDataAdapter("Select * from tablee", cn);
            cmdb = new SqlCommandBuilder(Da);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }
    }
}
