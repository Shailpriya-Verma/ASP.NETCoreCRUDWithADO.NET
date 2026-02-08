using Microsoft.Data.SqlClient;
using System.Data;
namespace ASP.NETCoreWebApp.Models
{
    public class DAL
    {
        private readonly DbHelper db;

        public DAL(DbHelper _db)
        {
            db = _db;
        }

        public int InsertData(string Procedure, SqlParameter[] parameter)
        {
            SqlConnection connection = db.GetConnection();
            SqlCommand cmd = new SqlCommand(Procedure,connection);
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (SqlParameter param in parameter)
            {
                if(param!=null)
                {
                    cmd.Parameters.Add(param);
                }
            }
            connection.Open();
            int res=cmd.ExecuteNonQuery();
            connection.Close();
            return res;
        }

        public DataTable SelectData(string procedure, SqlParameter[] parameter)
        {
            SqlConnection connection =db.GetConnection();
            SqlCommand cmd=new SqlCommand(procedure,connection);
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (SqlParameter param in parameter)
            {
                if (param != null)
                {
                    cmd.Parameters.Add(param);
                }
            }
            DataTable table  = new DataTable();
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            adapter.Fill(table);
            return table;
        }

    }
}
