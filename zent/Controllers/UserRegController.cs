using Microsoft.AspNetCore.Mvc;
using zent.Models;
using System; 

namespace zent.Controllers
{
    public class UserRegController : Controller
    {
        FinanceDB dbobj = new FinanceDB();

        public IActionResult Index_Pageload()
        {
            return View();
        }

        public IActionResult Index_click(FinanceCls objcls)
        {
            try
            {
                if (ModelState.IsValid)
                {
                   
                    objcls.ltype = "User"; 

                    string resp = dbobj.UserRegDB(objcls);
                    TempData["msg"] = resp;

                    if (resp.Contains("succesfully"))
                    {
                        return RedirectToAction("Login_Pageload", "Login");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "Registration Error: " + ex.Message;
            }

            return View("Index_Pageload", objcls);
        }
    }
}