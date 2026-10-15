using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SITS.SIN.BRS.Controllers
{
    public class TestController : Controller
    {
        // GET: Test
        public ActionResult TestMethod()
        {
            return View();
        }
        public JsonResult TestSave()
        {
            return Json(true, JsonRequestBehavior.AllowGet);
        }
    }
}