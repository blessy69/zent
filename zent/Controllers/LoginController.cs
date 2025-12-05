using Microsoft.AspNetCore.Mvc;
using zent.Models;
using System;
using Microsoft.AspNetCore.Http; 

namespace zent.Controllers
{
    public class LoginController : Controller
    {
        FinanceDB dbobj = new FinanceDB();

        public IActionResult Login_Pageload()
        {
            return View();
        }

        public IActionResult Login_click(FinanceCls objcls)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var (userType, userId) = dbobj.LoginDB(objcls);
                    if (userId > 0)
                    {
                        HttpContext.Session.SetInt32("RegId", userId);
                        TempData["msg"] = "Login successful!";
                        return RedirectToAction("balance_Pageload", "Balance");
                    }
                    else
                    {
                        TempData["msg"] = "Invalid Username or Password.";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["msg"] = "An error occurred: " + ex.Message;
            }
            return View("Login_Pageload", objcls); 
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("RegId");
            TempData["msg"] = "You have been successfully logged out.";
            return RedirectToAction("Login_Pageload", "Login");
        }
    }
}