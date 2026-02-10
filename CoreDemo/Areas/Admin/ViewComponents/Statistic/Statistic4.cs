using DataAccessLayer.Concrete;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace CoreDemo.Areas.Admin.ViewComponents.Statistic
{
    public class Statistic4 : ViewComponent
    {
        Context Context = new Context();
        public IViewComponentResult Invoke()
        {
            ViewBag.v1 = Context.Admins.Where(x=>x.AdminID ==1).Select(x=>x.Name).FirstOrDefault();
            ViewBag.v2 = Context.Admins.Where(x=>x.AdminID ==1).Select(x=>x.ImageURL).FirstOrDefault();
            ViewBag.v3 = Context.Admins.Where(x=>x.AdminID ==1).Select(x=>x.ShortDescription).FirstOrDefault();
            return View();
        }
    }
}
