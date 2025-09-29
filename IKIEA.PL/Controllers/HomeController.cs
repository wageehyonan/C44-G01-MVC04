using System.Diagnostics;
using IKIEA.BL.Services;
using IKIEA.DL.Migrations;
using IKIEA.DL.Reposatories.DepartmentRepo;
using Microsoft.AspNetCore.Mvc;

namespace IKIEA.PL.Controllers
{
    public class HomeController : Controller
    {
        

        public IActionResult Index()
        { 
           
            
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        
    }
}
