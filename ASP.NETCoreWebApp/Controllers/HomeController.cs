using System.Data;
using System.Diagnostics;
using ASP.NETCoreWebApp.Models;
using ASP.NETCoreWebApp.Models.BAL;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NETCoreWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly EmployeeBAL _bal;
        public HomeController(ILogger<HomeController> logger,EmployeeBAL bal)
        {
            _logger = logger;
            _bal= bal;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveEmployee(EmployeeModel emp)
        {
            if (emp.Photo != null)
            {
                Random random = new Random();
                
                string fileName = random.Next(1000, 9999)+emp.Photo.FileName; 
                string path = "wwwroot/Uploads/" + fileName;

                emp.Photo.CopyTo(new FileStream(path, FileMode.Create));

                emp.PhotoPath = fileName;
            }

            int res = _bal.AddEmployeeData(emp);
            return Json(res);
        }

        public IActionResult getEmployeeData()
        {
            DataTable dt=_bal.getEmployeeData();
            List<EmployeeModel> list = new List<EmployeeModel>();
            foreach(DataRow row in dt.Rows)
            {
                EmployeeModel emp = new EmployeeModel();
                emp.Id = Convert.ToInt32(row["EmployeeId"]);
                emp.Name = row["Name"].ToString();
                emp.Mobile = row["Mobile"].ToString();
                emp.Skills = row["Skills"].ToString();
                emp.Gender = row["Gender"].ToString();
                emp.PhotoPath = row["Photo"].ToString();
                list.Add(emp);
            }
            return Json(list);
        }

        public IActionResult UpdateEmployee(EmployeeModel emp)
        {
            if(emp.Photo!=null)
            {
                string filename = Guid.NewGuid().ToString()+Path.GetExtension(emp.Photo.FileName);
                string path = Path.Combine
                    (Directory.GetCurrentDirectory(),
                        "wwwroot",
                        "Uploads",
                        filename
                    );
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    emp.Photo.CopyTo(stream);
                }

                emp.PhotoPath=filename;
            }
            int res =_bal.UpdateEmployeeData(emp);
            return Json(res);
        }


        public IActionResult DeleteEmployeeData(int id)
        {
            int res = _bal.DeleteEmployeeData(id);
            if (res > 0)
                return Json("Successfully Deleted Data..");

            return Json("Something Went Wrong!!");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
