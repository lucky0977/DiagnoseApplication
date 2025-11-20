
using System;
using System.Data;
using System.Windows.Forms;

namespace DiagnoseApplication
{
    public partial class Testes : Form
    {
        public Testes()
        {
            InitializeComponent();
            Con = new Functions();
            ShowTests();
        }

        Functions Con;

        int Key = 0;  // <-- ADD THIS

        private void ShowTests()
        {
            string Query = "SELECT * FROM TestTbl";
            TesteDGV.DataSource = Con.GetData(Query);
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (TNameTb.Text == "" || TCostTb.Text == "")
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string TName = TNameTb.Text;
                    string Cost = TCostTb.Text;

                    string Query = "INSERT INTO TestTbl (TestName, TestCost) VALUES ('{0}', '{1}')";
                    Query = string.Format(Query, TName, Cost);

                    Con.SetData(Query);
                    ShowTests();

                    MessageBox.Show("Test Added!!!");

                    TNameTb.Text = "";
                    TCostTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void TesteDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (TesteDGV.SelectedRows.Count == 0)
                return;

            // Fill textboxes
            TNameTb.Text = TesteDGV.SelectedRows[0].Cells[1].Value.ToString();
            TCostTb.Text = TesteDGV.SelectedRows[0].Cells[2].Value.ToString();

            // Assign Key (ID)
            if (TNameTb.Text == "" || TCostTb.Text == "")
            {
                Key = 0;
            }
            else
            {
                Key = Convert.ToInt32(TesteDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void EditBtn_Click(object sender, EventArgs e)
        {
            if (TNameTb.Text == "" || TCostTb.Text == "")
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {
                    string TName = TNameTb.Text;
                    string Cost = TCostTb.Text;

                    string Query = "update TestTbl set TestName = '{0}', TestCost = {1} where TestCode = {2}";
                    Query = string.Format(Query, TName, Cost);

                    Con.SetData(Query);
                    ShowTests();

                    MessageBox.Show("Test Updated!!!");

                    TNameTb.Text = "";
                    TCostTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {

            if (TNameTb.Text == "" || TCostTb.Text == "")
            {
                MessageBox.Show("Missing Data!!!");
            }
            else
            {
                try
                {

                    string Query = "Delete from TestTbl where TestCode = {0}";
                    Query = string.Format(Query, Key);

                    Con.SetData(Query);
                    ShowTests();

                    MessageBox.Show("Test Deleted!!!");

                    TNameTb.Text = "";
                    TCostTb.Text = "";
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

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Patients Obj = new Patients();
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














