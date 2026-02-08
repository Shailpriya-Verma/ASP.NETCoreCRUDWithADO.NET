using Microsoft.Data.SqlClient;
using System.Data;

namespace ASP.NETCoreWebApp.Models.BAL
{
    public class EmployeeBAL
    {
        private readonly DAL dal;
        public EmployeeBAL(DAL _dal)
        {
            dal=_dal;
        }
        public int AddEmployeeData(EmployeeModel emp)
        {
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter ("@Name",emp.Name),
                new SqlParameter ("@Mobile",emp.Mobile),
                new SqlParameter ("@Gender",emp.Gender),
                new SqlParameter ("@Skills",emp.Skills),
                new SqlParameter ("@Photo",emp.PhotoPath)
            };
            int res=dal.InsertData("sp_InsertEmployee", parameter);
            return res;
        }

        public DataTable getEmployeeData()
        {
            SqlParameter[] parameter = new SqlParameter[]
            {
            };
            DataTable res = dal.SelectData("sp_GetEmployees", parameter);
            return res;
        }

        public int UpdateEmployeeData(EmployeeModel emp)
        {
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter ("@EmployeeId",emp.Id),
                new SqlParameter ("@Name",emp.Name),
                new SqlParameter ("@Mobile",emp.Mobile),
                new SqlParameter ("@Gender",emp.Gender),
                new SqlParameter ("@Skills",emp.Skills),
                new SqlParameter ("@Photo",emp.PhotoPath)
            };
            int res = dal.InsertData("sp_UpdateEmployee", parameter);
            return res;
        }
        public int DeleteEmployeeData(int id)
        {
            SqlParameter[] parameter = new SqlParameter[]
            {
                new SqlParameter ("@EmployeeId",id),
            };
            int res = dal.InsertData("sp_DeleteEmployee", parameter);
            return res;
        }
    }
}
