using System;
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
    public partial class Diagnoses : Form
    {
        public Diagnoses()
        {
            InitializeComponent();
            Con = new Functions();
            GetTests();
            GetPatients();
            ShowDiagnosis();
        }
        int TestPrice = 0;
        private void GetTests()
        {
            try
            {
                string Query = "Select * from TestTbl";
                TestCb.ValueMember = Con.GetData(Query).Columns["TestCode"].ToString();
                TestCb.DisplayMember = Con.GetData(Query).Columns["TestName"].ToString();
                TestPrice = Convert.ToInt32(Con.GetData(Query).Rows[0]["TestCost"].ToString());
                TestCb.DataSource = Con.GetData(Query);

            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }

        }
        private void GetPatients()
        {
            string Query = "Select * from PatientTbl";
            PatientCb.DisplayMember = Con.GetData(Query).Columns["PatCode"].ToString();


            PatientCb.DataSource = Con.GetData(Query);
        }
        Functions Con;

        //public object ResultTb { get; private set; }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void ShowDiagnosis()
        {
            string Query = "Select * from DiagnosisTbl";
            DiagnoseDGV.DataSource = Con.GetData(Query);
        }
        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (DOBTb.Text == "" || PatientCb.SelectedIndex == -1 || TestCb.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {

                    string PCode = PatientCb.SelectedValue.ToString();
                    string TCode = TestCb.SelectedValue.ToString();
                    string Result = panel.Text;
                    string DOB = DOBTb.Value.Date.ToShortDateString();

                    string Query = "insert into DiagnosisTbl values ('{0}','{1}','{2}','{3}','{4}')";
                    Query = string.Format(Query, DOB, PCode, TCode, Con, Result);
                    Con.SetData(Query);
                    MessageBox.Show("Result Added!!!");
                    ShowDiagnosis();
                    panel.Text = "";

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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Home Obj = new Home();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Patients Obj = new Patients();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Testes Obj = new Testes();
            Obj.Show();
            this.Hide();
        }
    }
}

















