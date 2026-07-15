using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Mvc5App.Models;

namespace Mvc5App.Controllers
{
  public class ProductController : Controller
  {
    private MVC5DBEntities db = new MVC5DBEntities();

    // GET: Product
    public ActionResult Index()
    {
      return View(db.Products.ToList());
    }

    // GET: Product/Details/5
    public ActionResult Details(byte? id)
    {
      if (id == null)
      {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
      }
      Product product = db.Products.Find(id);
      if (product == null)
      {
        return HttpNotFound();
      }
      return View(product);
    }

    // GET: Product/Create
    public ActionResult Create()
    {
      return View();
    }

    // POST: Product/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to, for 
    // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Create([Bind(Include = "Id,Name,Price")] Product product, HttpPostedFileBase Image)
    {
      //image upload
      if (Image != null)
      {
        if (Image.ContentLength > 1 * 1024 * 1024)
        {
          ModelState.AddModelError("Image", $"upload limit is 1MB, upload file size is {Image.ContentLength / (1 * 1024D * 1024)} MB");
          //ViewBag.Image = Image;
          return View(product);
        }

        string imagePath = $@"\Content\images\{Guid.NewGuid()}-{Image.FileName}";

        string filePath = Server.MapPath(imagePath);

        Image.SaveAs(filePath);

        product.ImagePath = imagePath;

      }

      if (ModelState.IsValid)
      {
        db.Products.Add(product);
        db.SaveChanges();
        return RedirectToAction("Index");
      }

      return View(product);
    }

    // GET: Product/Edit/5
    public ActionResult Edit(byte? id)
    {
      if (id == null)
      {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
      }
      Product product = db.Products.Find(id);
      if (product == null)
      {
        return HttpNotFound();
      }
      return View(product);
    }

    // POST: Product/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to, for 
    // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public ActionResult Edit([Bind(Include = "Id,Name,ImagePath,Price")] Product product)
    {
      if (ModelState.IsValid)
      {
        db.Entry(product).State = EntityState.Modified;
        db.SaveChanges();
        return RedirectToAction("Index");
      }
      return View(product);
    }

    // GET: Product/Delete/5
    public ActionResult Delete(byte? id)
    {
      if (id == null)
      {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
      }
      Product product = db.Products.Find(id);
      if (product == null)
      {
        return HttpNotFound();
      }
      return View(product);
    }

    // POST: Product/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public ActionResult DeleteConfirmed(byte id)
    {
      Product product = db.Products.Find(id);
      db.Products.Remove(product);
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
