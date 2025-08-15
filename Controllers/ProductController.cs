using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Practice.EF; 
using Practice.DTOs;
using AutoMapper;
using Microsoft.Ajax.Utilities;

namespace Practice.Controllers
{
    public class ProductController : Controller
    {
        ECommerceDBEntities db = new ECommerceDBEntities();
        static Mapper GetMapper()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<Product,ProductDTO>().ReverseMap();
            });
            return new Mapper(config);
        }
        // GET: Product
        public ActionResult Index()
        {
            var data = db.Products.ToList();
            var Product = GetMapper().Map<List<ProductDTO>>(data);
            return View(Product);
        }
        public ActionResult AddtoCart(int id)
        {
            var ad = db.Products.Find(id);
            var pd = GetMapper().Map<ProductDTO>(ad);
            pd.Stock = 1;
            List<ProductDTO> cart = null;
            if (Session["cart"] == null)
            {
                cart = new List<ProductDTO>();
            }
            else
            {
                cart = (List<ProductDTO>)Session["cart"];
            }
            var prod = (from p in cart where p.ProductId == id select p).SingleOrDefault();
            if(prod !=null)
            {
                prod.Stock += 1;
            }
            else cart.Add(pd);
            Session["cart"] = cart;
            return RedirectToAction("Index");

        }
        public ActionResult Cart()
        {
            var cart = (List<ProductDTO>)Session["cart"];
            return View(cart);
        }
        public ActionResult Increase(int id)
        {
            var cart = (List<ProductDTO>)Session["cart"];
            var prod = (from p in cart where p.ProductId == id select p).SingleOrDefault();
            prod.Stock += 1;
            if (prod.Stock  >10)
            {
                prod.Stock = 10; 
            }
            return RedirectToAction("Cart");

        }
        public ActionResult Decrease(int id)
        {
            var cart = (List<ProductDTO>)Session["cart"];
            var prod = (from p in cart where p.ProductId == id select p).SingleOrDefault();
                prod.Stock -= 1;
            if (prod.Stock <= 1)
            {
                cart.Remove(prod);
                return RedirectToAction("Cart");
            }
            return RedirectToAction("Cart");

        }
    }
}