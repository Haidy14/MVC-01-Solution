using Microsoft.AspNetCore.Mvc;
using MVC_01.Models;

namespace MVC_01.Controllers
{
    public class ProductsController : Controller
    {
        //BaseUrl:https://localhost:7159
        //BaseUrl/Products/Index
        public ViewResult Index()
        {
            //var Result=new ViewResult();
            //return Result;
            return View();
        }

        //BaseUrl/Products/GetProduct

        public JsonResult GetProduct()
        {
            var Products = new List<Product>()
            {
                new Product(){Id=1,Name="laptob"},
                new Product(){Id=2,Name="phone"},
            };
            return Json(Products);
        }


        public RedirectToActionResult Redirect()
        {
            return RedirectToAction(nameof(GetProduct));
        }


        public ContentResult content()
        {
            return Content("<h1>Hello To Web<h1>","text/html");
        }



        public FileResult DownloadFile()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "css", "site.css");

            var fileBytes = System.IO.File.ReadAllBytes(filePath);

            return File(fileBytes, "text/css", "MyCss.css");
        }





        //BASEURL/Products/GetProducts/0
        //BASEURL/ProductsCode/1

        //[HttpGet("ProductCode/{id:int}")]
        public IActionResult GetProducts(int id)
        {
            if (id == 0)
            {
                return BadRequest();
            }


            if (id != 3)
            {
                return NotFound();
            }


            var products = new List<Product>()
            {
                new Product(){Id=1,Name="Laptop"},
                new Product(){Id=2,Name="PC"},
                new Product(){Id=3,Name="PS"},
                new Product(){Id=4,Name="Conditioner"},
            };

            return Json(products);
        }



        public RedirectResult RedirectToFacebook()
        {
            return Redirect("https://www.facebook.com/");
        }

    }
}
