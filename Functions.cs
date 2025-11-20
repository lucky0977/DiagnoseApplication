//using System;
//using System.Data;
//using Microsoft.Data.SqlClient;
//// ✅ Add this namespace

//namespace DiagnoseApplication
//{
//    internal class Functions
//    {
//        private string ConStr;           // ✅ Define connection string variable
//        private SqlConnection Con;
//        private SqlCommand Cmd;
//        private DataTable dt;
//        private SqlDataAdapter Sda;

//        public Functions()
//        {
//            // ✅ Fixed variable name: ConStr (not Constraint)
//            ConStr = ConStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Dell\Documents\DiagnoseDB.mdf;Integrated Security=True;Connect Timeout=30";



//            Con = new SqlConnection(ConStr);
//            Cmd = new SqlCommand();
//            Cmd.Connection = Con;
//        }

//        // ✅ For SELECT queries
//        public DataTable GetData(string Query)
//        {
//            dt = new DataTable();
//            using (Sda = new SqlDataAdapter(Query, Con))
//            {
//                Sda.Fill(dt);
//            }
//            return dt;
//        }

//        // ✅ For INSERT / UPDATE / DELETE queries
//        public int SetData(string Query)
//        {
//            int count = 0;
//            try
//            {
//                if (Con.State == ConnectionState.Closed)
//                {
//                    Con.Open();
//                }

//                Cmd.CommandText = Query;
//                count = Cmd.ExecuteNonQuery();
//            }
//            finally
//            {
//                if (Con.State == ConnectionState.Open)
//                {
//                    Con.Close();
//                }
//            }
//            return count;
//        }
//    }
//}

















using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;





namespace DiagnoseApplication
{
    internal class Functions
    {
        private readonly string ConStr;
        private readonly SqlConnection Con;
        private readonly SqlCommand Cmd;
        private DataTable dt;
        private SqlDataAdapter Sda;

        public Functions()
        {

            ConStr = @"Data Source=(localdb)\MSSQLLocalDB;
           Initial Catalog=DiagnosehDB1;
           Integrated Security=True;
           Connect Timeout=30;";
           

            Con = new SqlConnection(ConStr);
            Cmd = new SqlCommand();
            Cmd.Connection = Con;
        }

        public DataTable GetData(string Query)
        {
            dt = new DataTable();
            using (Sda = new SqlDataAdapter(Query, Con))
            {
                Sda.Fill(dt);
            }
            return dt;
        }

        public int SetData(string Query)
        {
            int count = 0;
            try
            {
                if (Con.State == ConnectionState.Closed)
                {
                    Con.Open();
                }

                Cmd.CommandText = Query;
                count = Cmd.ExecuteNonQuery();
            }
            finally
            {
                if (Con.State == ConnectionState.Open)
                {
                    Con.Close();
                }

            }
            return count;
        }
    }
}
