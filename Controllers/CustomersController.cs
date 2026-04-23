using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AutoInsuranceQuote.Models;

namespace AutoInsuranceQuote.Controllers
{
    public class CustomersController : Controller
    {
        private AutoInsuranceEntities db = new AutoInsuranceEntities();

        // GET: Customers
        public ActionResult Index()
        {
            return View(db.Customers.ToList());
        }

        // GET: Customers/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // GET: Customers/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                decimal monthlyQuote = 50;
                int driverAge = DateTime.Today.Year - customer.DateOfBirth.Year;

                if (customer.DateOfBirth > DateTime.Today.AddYears(-driverAge))
                {
                    driverAge--;
                }

                if (driverAge <= 18)
                {
                    monthlyQuote += 100;
                }
                else if (driverAge >= 19 && driverAge <= 25)
                {
                    monthlyQuote += 50;
                }
                else
                {
                    monthlyQuote += 25;
                }

                if (customer.CarYear < 2000)
                {
                    monthlyQuote += 25;
                }

                if (customer.CarYear > 2015)
                {
                    monthlyQuote += 25;
                }

                if (customer.CarMake.ToLower() == "porsche")
                {
                    monthlyQuote += 25;

                    if (customer.CarModel.ToLower() == "911 carrera")
                    {
                        monthlyQuote += 25;
                    }
                }

                monthlyQuote += customer.SpeedingTickets * 10;

                if (customer.DUI)
                {
                    monthlyQuote += monthlyQuote * 0.25m;
                }

                if (customer.CoverageType)
                {
                    monthlyQuote += monthlyQuote * 0.50m;
                }

                customer.Quote = monthlyQuote;
                db.Customers.Add(customer);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(customer);
        }

        // GET: Customers/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType,Quote")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                db.Entry(customer).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(customer);
        }

        // GET: Customers/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Customer customer = db.Customers.Find(id);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Customer customer = db.Customers.Find(id);
            db.Customers.Remove(customer);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Admin()
        {
            return View(db.Customers.ToList());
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
