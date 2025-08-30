using Microsoft.AspNetCore.Mvc;

namespace MVCDemoD02.Controllers
{
    public class TestController : Controller
    {
        /*------------------------------------------------------------------*/
        //public IActionResult Index()
        //{
        //    return View();
        //}
        /*------------------------------------------------------------------*/
        /// Action
        /// 1- Can't be private
        /// 2- Can't be static
        /// 3- Can't be overload
        /*------------------------------------------------------------------*/
        // XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX No OverLoad
        //public string ShowHello1(int x)
        //{
        //    return "Hello from Test Controller Show Hello 1";
        //}
        /*------------------------------------------------------------------*/
        // Action
        // Controller/Action
        // Test/ShowHello1
        public string ShowHello1()
        {
            return "Hello from Test Controller Show Hello 1";
        }
        /*------------------------------------------------------------------*/
        public ContentResult ShowHello2()
        {
            // Declare Object
            ContentResult contentResult = new ContentResult();

            // Set Return
            contentResult.Content = "Hello from Test Controller Show Hello 2";

            // Return Result
            return contentResult;
        }
        /*------------------------------------------------------------------*/
        public ViewResult ShowHello3()
        {
            // Declare Object
            ViewResult viewResult = new ViewResult();

            // Set Return
            viewResult.ViewName = "ShowHello3View";

            // Return Result
            return viewResult;
        }
        /*------------------------------------------------------------------*/
        public ViewResult ShowHello4()
        {
            // Best Pratice
            // Return View With Same Name With Action
            return View();
        }
        /*------------------------------------------------------------------*/
        public IActionResult ShowHello5()
        {
            // Best Pratice
            // Return View With Same Name With Action
            return View();
        }
        /*------------------------------------------------------------------*/
        /// Types Of Return Of Action : IActionResult
        /// 1- Content "String"     => ContentResult
        /// 2- View "cshtml"        => ViewResult
        /// 3- JavaScript           => JavaScriptResult
        /// 4- JSON                 => JsonResult
        /// 5- NotFound             => NotFoundResult
        /// 6- File                 => FileResult
        /*------------------------------------------------------------------*/
        public IActionResult PassDataV01()
        {
            // Connect To Get Data From DataBase
            int x = 10;
            ViewData["VarX"] = x;
            return View();
        }
        /*------------------------------------------------------------------*/
        public IActionResult PassDataV02()
        {
            // Connect To Get Data From DataBase
            int x = 10;
            ViewBag.VarX = x;
            return View();
        }
        /*------------------------------------------------------------------*/
    }
}
