using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Mvc5App.Models;
using Mvc5App.ViewModels;

namespace Mvc5App.Controllers
{
  public class InvoiceController : Controller
  {
    private MVC5DBEntities db = new MVC5DBEntities();

    // GET: Invoice
    public ActionResult Index()
    {
      return View(db.InvoiceMasters.ToList());
    }

    // GET: Invoice/Details/5
    [Authorize]
    public ActionResult Details(int? id)
    {
      if (id == null)
      {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
      }
      InvoiceMaster invoiceMaster = db.InvoiceMasters.Find(id);
      if (invoiceMaster == null)
      {
        return HttpNotFound();
      }
      return View(invoiceMaster);
    }

    // GET: Invoice/Create
    [Authorize]
    public ActionResult Create()
    {
      CreateDropdowns();
      return View(new InvoiceVM());
    }

    // POST: Invoice/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to, for 
    // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create(InvoiceVM invoice, string operation = "save")
    {
      CreateDropdowns();

      if (operation == "add")
      {
        invoice.InvoiceDetails.Add(new InvoiceDetail());
        ModelState.Clear();
        return PartialView(invoice);
      }
      else if (operation.StartsWith("delete"))
      {
        if (int.TryParse(operation.Replace("delete-", ""), out int index))
        {
          invoice.InvoiceDetails.RemoveAt(index);
          ModelState.Clear();
          return PartialView(invoice);
        }
      }

      if (ModelState.IsValid)
      {
        invoice.Total = invoice.InvoiceDetails.Sum(a => a.Quantity * a.UnitPrice);

        db.InvoiceMasters.Add(invoice.Convert());
        db.SaveChanges();
        return RedirectToAction("Index");
      }

      return PartialView(invoice);
    }

    // GET: Invoice/Edit/5
    public ActionResult Edit(int? id)
    {
      if (id == null)
      {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
      }
      InvoiceMaster invoiceMaster = db.InvoiceMasters.Find(id);
      if (invoiceMaster == null)
      {
        return HttpNotFound();
      }
      CreateDropdowns();
      var vm = new InvoiceVM(invoiceMaster);
      return View(vm);
    }
    [NonAction]
    private void CreateDropdowns()
    {
      ViewBag.Products = new SelectList(db.Products, "Id", "Name");
    }

    // POST: Invoice/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to, for 
    // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit(InvoiceVM invoice, string operation = "save")
    {
      CreateDropdowns();

      if (operation == "add")
      {
        invoice.InvoiceDetails.Add(new InvoiceDetail());
        ModelState.Clear();
        return PartialView(invoice);
      }
      else if (operation.StartsWith("delete"))
      {
        if (int.TryParse(operation.Replace("delete-", ""), out int index))
        {
          invoice.InvoiceDetails.RemoveAt(index);
          ModelState.Clear();
          return PartialView(invoice);
        }
      }

      if (ModelState.IsValid)
      {
        invoice.Total = invoice.InvoiceDetails.Sum(a => a.Quantity * a.UnitPrice);

        var oldData = db.InvoiceMasters.Find(invoice.InvId);

        if(oldData != null)
        {
          db.InvoiceDetails.RemoveRange(oldData.InvoiceDetails);
          db.InvoiceMasters.Remove(oldData);          
        }


        db.InvoiceMasters.Add(invoice.Convert());
        db.SaveChanges();
        return RedirectToAction("Index");
      }

      return PartialView(invoice);
    }

    // GET: Invoice/Delete/5
    public ActionResult Delete(int? id)
    {
      if (id == null)
      {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
      }
      InvoiceMaster invoiceMaster = db.InvoiceMasters.Find(id);
      if (invoiceMaster == null)
      {
        return HttpNotFound();
      }
      return View(invoiceMaster);
    }

    // POST: Invoice/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(int id)
    {
      InvoiceMaster invoiceMaster = db.InvoiceMasters.Find(id);
      db.InvoiceDetails.RemoveRange(invoiceMaster.InvoiceDetails);
      db.InvoiceMasters.Remove(invoiceMaster);
      db.SaveChanges();
      return RedirectToAction("Index");
    }

    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        db.Dispose();
      }
      base.Dispose(disposing);
    }
  }
}
