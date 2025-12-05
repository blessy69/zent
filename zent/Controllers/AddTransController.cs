using Microsoft.AspNetCore.Mvc;
using zent.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using System;

namespace zent.Controllers
{
    public class AddTransController : Controller
    {
        FinanceDB dbobj = new FinanceDB();
        public IActionResult Trans_Pageload()
        {
            int userId = HttpContext.Session.GetInt32("RegId") ?? 0;

            if (userId == 0)
            {
                TempData["ErrorMessage"] = "You must be logged in to add a transaction.";
                return RedirectToAction("Login_Pageload", "Login");
            }

            FinanceCls newTransaction = new FinanceCls
            {
                AccountList = dbobj.GetAccounts(userId),
                CategoryList = dbobj.GetCategories()
            };

            return View(newTransaction);
        }

        [HttpPost]
        public IActionResult Trans_click(FinanceCls objcls)
        {
            objcls.User_Id = HttpContext.Session.GetInt32("RegId") ?? 0;
            string result;

            if (objcls.User_Id == 0)
            {
                TempData["ErrorMessage"] = "User not logged in. Please log in again.";
                return RedirectToAction("Login_Pageload", "Login");
            }
            if (objcls.TId > 0)
            {
                result = dbobj.UpdateTransactionDB(objcls);
            }
            else
            {
                result = dbobj.AddTransaction(objcls);
            }
            if (result.Contains("success"))
            {
                TempData["SuccessMessage"] = result;
                return RedirectToAction("ViewT_Pageload", "ViewTrans");
            }
            else
            {
                objcls.AccountList = dbobj.GetAccounts(objcls.User_Id);
                objcls.CategoryList = dbobj.GetCategories();
                TempData["ErrorMessage"] = result;
                TempData["IsEditMode"] = objcls.TId > 0;
                return View("Trans_Pageload", objcls);
            }
        }
        public IActionResult EditTransaction(int tId)
        {
            if (tId <= 0)
            {
                TempData["ErrorMessage"] = "Invalid transaction ID for editing.";
                return RedirectToAction("ViewT_Pageload", "ViewTrans");
            }

            FinanceCls transactionToEdit = dbobj.GetSingleTransaction(tId);

            if (transactionToEdit == null)
            {
                TempData["ErrorMessage"] = "Transaction not found.";
                return RedirectToAction("ViewT_Pageload", "ViewTrans");
            }
            transactionToEdit.AccountList = dbobj.GetAccounts(HttpContext.Session.GetInt32("RegId") ?? 0);
            transactionToEdit.CategoryList = dbobj.GetCategories();

            TempData["IsEditMode"] = true;

            return View("Trans_Pageload", transactionToEdit);
        }
    }
}