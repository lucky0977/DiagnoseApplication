using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DiagnoseApplication
{
    public partial class Patients : Form
    {
        public Patients()
        {
            InitializeComponent();
            Con = new Functions();
            ShowPatients();
        }
        Functions Con;
        private void ShowPatients()
        {
            string Query = "Select * from PatientTbl";
            PatientsDGV.DataSource = Con.GetData(Query);
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (PNameTb.Text == "" || PhoneTb.Text == "" || AddressTb.Text == "" || GenCb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string Name = PNameTb.Text;
                    string Gender = GenCb.SelectedItem.ToString();
                    string DOB = DOBTb.Value.Date.ToShortDateString();
                    string Phone = PhoneTb.Text;
                    string PAddress = AddressTb.Text;
                    string Query = "INSERT INTO PatientTbl values ('{0}','{1}','{2}','{3}','{4}')";
                    Query = string.Format(Query, Name, Gender, DOB, Phone, PAddress);
                    Con.SetData(Query);
                    MessageBox.Show("Patient Added!!!");
                    ShowPatients();
                    PNameTb.Text = "";
                    PhoneTb.Text = "";
                    AddressTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void Patients_Load(object sender, EventArgs e)
        {

        }
        int Key = 0;
        private void PatientsDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            PNameTb.Text = PatientsDGV.SelectedRows[0].Cells[1].Value.ToString();
            GenCb.Text = PatientsDGV.SelectedRows[0].Cells[2].Value.ToString();
            DOBTb.Text = PatientsDGV.SelectedRows[0].Cells[3].Value.ToString();
            PhoneTb.Text = PatientsDGV.SelectedRows[0].Cells[4].Value.ToString();
            AddressTb.Text = PatientsDGV.SelectedRows[0].Cells[5].Value.ToString();

            // Assign Key (ID)
            if (PNameTb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(PatientsDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (PNameTb.Text == "" || PhoneTb.Text == "" || AddressTb.Text == "" || GenCb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string Name = PNameTb.Text;
                    string Gender = GenCb.SelectedItem.ToString();
                    string DOB = DOBTb.Value.Date.ToShortDateString();
                    string Phone = PhoneTb.Text;
                    string PAddress = AddressTb.Text;
                    string Query = "update PatientTbl set PatName = '{0}',PatGen = '{1}',PatDOB = '{2}',PatPhone = '{3}',PatAdd = '{4}' where PatCode = {5}";
                    Query = string.Format(Query, Name, Gender, DOB, Phone, PAddress, Key);
                    Con.SetData(Query);
                    MessageBox.Show("Patient Updated!!!");
                    ShowPatients();
                    PNameTb.Text = "";
                    PhoneTb.Text = "";
                    AddressTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (PNameTb.Text == "")
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {

                    string Query = "Delete from PatientTbl where PatCode = {0}";
                    Query = string.Format(Query, Key);
                    Con.SetData(Query);
                    MessageBox.Show("Test Deleted!!!");
                    ShowPatients();
                    PNameTb.Text = "";
                    PhoneTb.Text = "";
                    AddressTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login Obj = new Login();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Diagnoses Obj = new Diagnoses();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Testes Obj = new Testes();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Home Obj = new Home();
            Obj.Show();
            this.Hide();
        }
    }
}


















