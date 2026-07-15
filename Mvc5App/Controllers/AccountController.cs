using Mvc5App.Models;
using Mvc5App.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace Mvc5App.Controllers
{
  [Authorize]
  public class AccountController : Controller
  {

    private MVC5DBEntities db = new MVC5DBEntities();



    // GET: Account
    [AllowAnonymous]
    public ActionResult Login(string returnUrl)
    {
      
      return View();
    }
    [AllowAnonymous]
    [HttpPost]
    public ActionResult Login(LoginModel login, string returnUrl)
    {
      if (ModelState.IsValid)
      {
        User validUser = db.Users.FirstOrDefault(u => u.UserName == login.UserName && u.Password == login.Password);

        if(validUser != null)
        {
          FormsAuthentication.SetAuthCookie(validUser.UserName, login.RememberMe);
          if (!string.IsNullOrEmpty(returnUrl))
          {
            return RedirectPermanent(returnUrl);
          }
          else
          {
            return RedirectToAction("Index", "Home");
          }
        }

      }

      return View(login);
    }

    [HttpPost]
    public ActionResult Logout()
    {
      FormsAuthentication.SignOut();
      return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public ActionResult Register()
    {

      return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public ActionResult Register(RegisterModel register)
    {

      if (ModelState.IsValid)
      {
        bool exists = db.Users.Any(u => u.UserName == register.UserName);

        if (exists)
        {
          ModelState.AddModelError("UserName", "user exists, try another name");
          return View(register);
        }

        User user = new User()
        {
          UserName = register.UserName,
          Password = register.Password,
        };

        db.Users.Add(user);
        db.SaveChanges();
        return RedirectToAction("Login");

      }

      return View(register);
    }

  }
}