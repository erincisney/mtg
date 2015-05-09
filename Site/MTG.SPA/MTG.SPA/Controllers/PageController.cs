using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MTG.SPA.Controllers
{
    public class PageController : Controller
    {
        public ActionResult Index(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                id = "Home";

            var textInfo = new CultureInfo("en-US", false).TextInfo;
            var page = textInfo.ToTitleCase(id);

            return View(page);
        }
    }
}