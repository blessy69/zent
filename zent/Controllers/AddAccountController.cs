using Microsoft.AspNetCore.Mvc;
using zent.Models;
using Microsoft.AspNetCore.Http; 
using System; 

namespace zent.Controllers
{
    public class AddAccountController : Controller
    {
        FinanceDB dbobj = new FinanceDB();
        public IActionResult Acc_Pageload()
        {
            return View(new FinanceCls());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Acc_click(FinanceCls objcls)
        {
            int userId = HttpContext.Session.GetInt32("RegId") ?? 0;
            if (userId == 0)
            {
                TempData["ErrorMessage"] = "Session expired. Please log in again.";
                return RedirectToAction("Login_Pageload", "Login"); 
            }
            objcls.User_Id = userId;
            if (ModelState.IsValid)
            {
                string result = dbobj.AddAccountDB(objcls);
                if (result.Contains("successfully"))
                {
                    TempData["SuccessMessage"] = result;
                    return RedirectToAction("Trans_Pageload", "AddTrans");
                }
                else
                {
                    ModelState.AddModelError("", result);
                }
            }

            return View("Acc_Pageload", objcls);
        }
    }
}