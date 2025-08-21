using System.Diagnostics;
using CHECKBOXES.Models;
using Microsoft.AspNetCore.Mvc;

namespace CHECKBOXES.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        //Single CheckBox
        //public IActionResult Index()
        //{
        //    var model = new ViewModel()
        //    {
        //        AcceptTerm = false, // Initialize the checkbox state
        //        Text = "I accept the terms and conditions."
        //    };
        //    return View(model);
        //}

        //Multiple CheckBox
        public IActionResult Index()
        {
            var model = new ViewModel()
            {
                CheckBoxes = new List<CheckBoxOption>
                {
                    new CheckBoxOption { IsChecked = true, Text = "Cricket", Value = "Cricket" },
                    new CheckBoxOption { IsChecked = false, Text = "Football", Value = "Football" },
                    new CheckBoxOption { IsChecked = false, Text = "Hockey", Value = "Hockey" }
                }  
            };
            return View(model);
        }
        //Post Request for Single CheckBox
        //[HttpPost]
        //public IActionResult Index(ViewModel data)
        //{
        //    var value = new ViewModel()
        //    {
        //        AcceptTerm = data.AcceptTerm, // Capture the checkbox state
        //        Text = data.Text
        //    };
        //    return View();
        //}

        //Post Request for Multiple CheckBox
        [HttpPost]
        public IActionResult Index(ViewModel data)
        {

            return View();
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
