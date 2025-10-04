//HOMECONTROLLER

using System.Diagnostics;
using BankSystem.Models;
using Microsoft.AspNetCore.Mvc;
using BankSystem.Data;

namespace BankSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly BankDBContext _context;

        public HomeController(BankDBContext context)
        {
            _context = context;
        }



        // ✅ Index - Show all accounts
        public IActionResult Index()
        {
            // ✅ Find last account
            var lastAccount = _context.BankAccounts
                                      .Where(a => !string.IsNullOrEmpty(a.AccountNo) && a.AccountNo.Contains("-"))
                                      .ToList()
                                      .OrderByDescending(a =>
                                      {
                                          var parts = a.AccountNo.Split('-');
                                          return int.TryParse(parts[1], out int num) ? num : 0;
                                      })
                                      .FirstOrDefault();

            string nextAccountNo;

            if (lastAccount == null)
            {
                nextAccountNo = "223-5689"; // First account
            }
            else
            {
                string[] parts = lastAccount.AccountNo.Split('-');
                int prefix = int.Parse(parts[0]);
                int number = int.Parse(parts[1]);
                nextAccountNo = $"{prefix}-{number + 1}";
            }

            // ✅ Pass to View
            ViewBag.NextAccountNo = nextAccountNo;

            var bankAccounts = _context.BankAccounts.ToList();
            return View(bankAccounts);
        }


        // ✅ Edit (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(string id, BankAccount account)
        {
            if (id != account.AccountNo) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(account);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(account);
        }


        // ✅ Delete (GET - Confirm)
        public IActionResult Delete(string id)
        {
            var account = _context.BankAccounts.Find(id);
            if (account == null) return NotFound();

            return View(account);
        }

        // ✅ Delete (POST - Confirmed)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(string id)
        {
            var account = _context.BankAccounts.Find(id);
            if (account != null)
            {
                _context.BankAccounts.Remove(account);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Add(string name, int balance, string accountType, string status)
        {
            if (!string.IsNullOrWhiteSpace(name) && balance >= 0)
            {
                string newAccountNo;

                // ✅ Try to get last account with a valid format
                var lastAccount = _context.BankAccounts
                                          .Where(a => !string.IsNullOrEmpty(a.AccountNo) && a.AccountNo.Contains("-"))
                                          .ToList()
                                          .OrderByDescending(a =>
                                          {
                                              var parts = a.AccountNo.Split('-');
                                              return int.TryParse(parts[1], out int num) ? num : 0;
                                          })
                                          .FirstOrDefault();

                if (lastAccount == null)
                {
                    // ✅ First account
                    newAccountNo = "113-5670";
                }
                else
                {
                    string[] parts = lastAccount.AccountNo.Split('-');
                    int prefix = int.Parse(parts[0]);
                    int number = int.Parse(parts[1]);

                    // ✅ Increment only the number part
                    newAccountNo = $"{prefix}-{number + 1}";
                }

                var newAccount = new BankAccount
                {
                    AccountNo = newAccountNo,
                    Name = name,
                    Balance = balance,
                    AccountType = accountType,
                    Status = status
                };

                _context.BankAccounts.Add(newAccount);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}