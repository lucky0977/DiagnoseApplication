using System.Data;

namespace DiagnoseApplication
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
            Con = new Functions();
            //GetTotalCost();
            GetTotalPatients();
            GetTotalTestes();
        }
        Functions Con;

       public object CostLbl { get; private set; }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login Obj = new Login();
            Obj.Show();
            this.Hide();
        }



        private void GetTotalTestes()
        {
            try
            {
                string query = "SELECT COUNT(*) AS TotalTestes FROM TestTbl";

                DataTable dt = Con.GetData(query);

                if (dt.Rows.Count > 0)
                {
                    object totalCostObject = dt.Rows[0]["TotalTestes"];
                    string totalCost = (totalCostObject == DBNull.Value) ? "0" : totalCostObject.ToString();

                    TestLbl.Text = totalCost;
                }
                else
                {
                    TestLbl.Text = "0";
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);

            }
        }




        private void GetTotalPatients()
        {
            try
            {
                string query = "SELECT COUNT(*) AS TotalPat FROM PatientTbl";

                DataTable dt = Con.GetData(query);

                if (dt.Rows.Count > 0)
                {
                    object totalCostObject = dt.Rows[0]["Totalpat"];
                    string totalCost = (totalCostObject == DBNull.Value) ? "0" : totalCostObject.ToString();

                    PatLbl.Text = totalCost;
                }
                else
                {
                    PatLbl.Text = "0";
                }
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);

            }
        }









        //private void GetTotalCost()
        //{
        //    try
        //    {
        //        string query = "SELECT COUNT(*) AS TotalCost FROM TestTbl";

        //        DataTable dt = Con.GetData(query);

        //        if (dt.Rows.Count > 0)
        //        {
        //            object totalCostObject = dt.Rows[0]["TotalCost"];
        //            string totalCost = (totalCostObject == DBNull.Value) ? "0" : totalCostObject.ToString();

        //            CostLbl.Text = totalCost;
        //        }
        //        else
        //        {
        //            CostLbl.Text = "0";
        //        }
        //    }
        //    catch (Exception Ex)
        //    {
        //        MessageBox.Show(Ex.Message);

        //    }
        //}

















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
    }
}
