using Mvc5App.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Mvc5App.ViewModels
{
  
  public  class InvoiceVM
  {
   

    public int InvId { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString ="{0:yyyy/MM/dd}", ApplyFormatInEditMode = true, ConvertEmptyStringToNull = true, HtmlEncode = true, NullDisplayText ="Select Invoice Date")]
    [DisplayName("Invoice Date")]
    public System.DateTime Invdate { get; set; } = DateTime.Now;

    [DisplayName("Customer Name")]
    [Required, MinLength(4)]
    public string CustomerName { get; set; }
    public string Salesman { get; set; }

    [ScaffoldColumn(false)]
    public decimal Total { get; set; }

    public  List<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail> ();


    public InvoiceVM()
    {
      
    }

    public InvoiceVM(InvoiceMaster master)
    {
      this.InvId = master.InvId;
      this.CustomerName = master.CustomerName;
      this.Salesman = master.Salesman;
      this.Invdate = master.Invdate;
      this.Total = master.Total;
      this.InvoiceDetails = master.InvoiceDetails.ToList();
    }


    public InvoiceMaster Convert()
    {
      InvoiceMaster model = new InvoiceMaster();
      model.InvId = this.InvId;
      model.CustomerName = this.CustomerName;
      model.Salesman = this.Salesman;
      model.Invdate = this.Invdate;
      model.Total = this.Total;
      model.InvoiceDetails = this.InvoiceDetails;
      return model;

    }

  }


}