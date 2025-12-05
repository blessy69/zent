using Microsoft.AspNetCore.Mvc;
using zent.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;
using System;

namespace zent.Controllers
{
    public class ViewTransController : Controller
    {
        FinanceDB dbobj = new FinanceDB();
        public IActionResult ViewT_Pageload()
        {
            int userId = HttpContext.Session.GetInt32("RegId") ?? 0;

            if (userId == 0)
            {
                TempData["ErrorMessage"] = "Please log in to view your transaction history.";
                return RedirectToAction("Login_Pageload", "Login");
            }
            FinanceCls viewModel = new FinanceCls();
            try
            {
                List<FinanceCls> transactions = dbobj.GetTransactionHistory(userId);
                viewModel.TransactionList = transactions;
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error loading transactions: " + ex.Message;
                return View(viewModel);
            }
            return View(viewModel);
        }
        public IActionResult ViewT_cllick()
        {
            return RedirectToAction("ViewT_Pageload");
        }
        public IActionResult DeleteTransaction(int tId)
        {
            if (tId <= 0)
            {
                TempData["ErrorMessage"] = "Invalid transaction ID.";
                return RedirectToAction("ViewT_Pageload");
            }
            try
            {
                string result = dbobj.DeleteTransactionDB(tId);
                if (result.Contains("successfully"))
                {
                    TempData["SuccessMessage"] = result;
                }
                else
                {
                    TempData["ErrorMessage"] = "Error deleting transaction: " + result;
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Database error during deletion: " + ex.Message;
            }

            return RedirectToAction("ViewT_Pageload");
        }
    }
}