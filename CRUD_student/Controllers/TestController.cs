using Microsoft.AspNetCore.Mvc;

namespace CRUD_student.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Hello()
        {
            return Content("HELLO WORLD - GUMAGANA ANG CONTROLLER");
        }
    }
}