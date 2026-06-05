using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Mozo.Helper;
using System.Net.Http;

namespace Mozo.Controllers
{
    public class HomeController : BaseController
    {
        public HomeController(
            IHttpClientFactory _httpClientFactory) : base(_httpClientFactory)
        {

        }

        [AllowAnonymous]
        public IActionResult Index()
        {          
            return View();
        }

        [AllowAnonymous]
        public IActionResult About()
        {
            ViewData["Message"] = "Your application description page.";

            return View();
        }

        [AllowAnonymous]
        public IActionResult Contact()
        {
            ViewData["Message"] = "Your contact page.";
            return View();
        }


    }
}
