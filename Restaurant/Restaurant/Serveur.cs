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
    public partial class Serveur : Form
    {
        SqlConnection cn = new SqlConnection(@"Server=.\SQLEXPRESS; DataBase=Restaurant; integrated Security=true");
        SqlDataAdapter Da;
        SqlCommand cmd;
        SqlDataReader Dr;
        SqlCommandBuilder cmdb;
        DataTable Dt = new DataTable();
        DataSet ds = new DataSet();

        public Serveur()
        {
            InitializeComponent();
        }

        private void Serveur_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            AdminMain Am = new AdminMain();
            this.Hide();
            Am.ShowDialog();
            this.Close();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            LoginAdmin LA = new LoginAdmin();
            this.Hide();
            LA.ShowDialog();
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (Numajt.Text == "" || Nomajt.Text == "" || Prenomajt.Text == "" || loginajt.Text == "" || passajt.Text == "" || actifajt.Text == "" || nbrresajt.Text == "")
                MessageBox.Show("Remplir tous les champs", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    Da = new SqlDataAdapter("Select * from Serveur", cn);
                    cmdb = new SqlCommandBuilder(Da);
                    Da.Fill(ds, "Serveur");
                    DataRow r = ds.Tables["Serveur"].NewRow();
                    r[0] = Numajt.Text;
                    r[1] = Nomajt.Text;
                    r[2] = Prenomajt.Text;
                    r[3] = loginajt.Text;
                    r[4] = passajt.Text;
                    r[5] = actifajt.Text;
                    r[6] = nbrresajt.Text;

                    ds.Tables["Serveur"].Rows.Add(r);
                    Da.Update(ds, "Serveur");
                    MessageBox.Show("Le Serveur a été bien ajouté !", "Add State", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error : " + ex.Message, "Add State", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (NumM.Text == "")
                MessageBox.Show("Entre un ID valide", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                cmd = new SqlCommand("Select * from Serveur where IDSer = " + NumM.Text, cn);
                cn.Open();
                Dr = cmd.ExecuteReader();
                while (Dr.Read())
                {
                    NumMM.Text = Dr[0].ToString();
                    NomM.Text = Dr[1].ToString();
                    PrenomM.Text = Dr[2].ToString();
                    LoginM.Text = Dr[3].ToString();
                    PassM.Text = Dr[4].ToString();
                    ActifM.Text = Dr[5].ToString();
                    nbResM.Text = Dr[6].ToString();
                }
                Dr.Close();
                cn.Close();
            }
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            try
            {
                cmd = new SqlCommand("Update Serveur set IDSer = " + NumMM.Text + ",NomSer = '" + NomM.Text + "',PrenomSer = '" + PrenomM.Text + "',login = '" + LoginM.Text + "',Password = '" + PassM.Text + "',actif = '" + ActifM.Text + "',nbrRes = " + nbResM.Text + " Where IDSer = " + NumM.Text, cn);
                cn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Le Serveur a été bien Modifié !", "Update State", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch
            {
                MessageBox.Show("Remplir tous les champs ou vérifier les données", "Update State", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            if (NumS.Text == "")
                MessageBox.Show("Entrez des Données Valide", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    cmd = new SqlCommand("Delete from Serveur where IDSer = " + NumS.Text, cn);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Le Serveur a été bien Supprimé !", "Delete State", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            dataGridView1.Size = new Size(561, 272);
            Dt.Clear();
            Da = new SqlDataAdapter("Select * from Serveur", cn);
            cmdb = new SqlCommandBuilder(Da);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
            
        }

        private void pictureBox11_Click_1(object sender, EventArgs e)
        {
            Form1 F1 = new Form1();
            this.Hide();
            F1.ShowDialog();
            this.Close();
        }

        private void pictureBox9_Click_1(object sender, EventArgs e)
        {
            AdminMain AM = new AdminMain();
            this.Hide();
            AM.ShowDialog();
            this.Close();
        }

        private void passajt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
