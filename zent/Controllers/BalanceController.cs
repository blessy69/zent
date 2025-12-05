using Microsoft.AspNetCore.Mvc;
using zent.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System;

namespace zent.Controllers
{
    public class BalanceController : Controller
    {
        FinanceDB dbobj = new FinanceDB();

        public IActionResult balance_pageload()
        {
            int userId = HttpContext.Session.GetInt32("RegId") ?? 0;

            if (userId == 0)
            {
                TempData["ErrorMessage"] = "Please log in to view your account balances.";
                return RedirectToAction("Login_Pageload", "Login");
            }
            FinanceCls viewModel = new FinanceCls();

            try
            {
                List<FinanceCls> balances = dbobj.GetAccountBalances(userId);
                viewModel.AccountBalanceList = balances;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading account balances: " + ex.Message;
            }

            return View(viewModel);
        }

        public IActionResult balance_click()
        {
            return RedirectToAction("balance_pageload");
        }
    }
}