using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mvc5App.ViewModels
{
  public class LoginModel
  {
    [Required]
    [StringLength(50)]
    
    public string UserName { get; set; }
    [Required]
    [StringLength(50)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [DisplayName("Remember Me?")]
    public bool RememberMe { get; set; }
  }

  public class RegisterModel
  {
    [Required]
    [StringLength(50)]
    public string UserName { get; set; }
    [Required]
    [StringLength(50)]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Compare("Password")]
    [DataType(DataType.Password)]
    public string ComparePassword { get; set; }
  }

}