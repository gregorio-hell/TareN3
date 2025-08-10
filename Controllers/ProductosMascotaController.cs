using Microsoft.AspNetCore.Mvc;
using Tarea3._1.Models;
using System.Collections.Generic;

namespace Tarea3._1.Controllers
{
    public class ProductosMascotaController : Controller
    {
        private static List<ProductoMascota> productos = new List<ProductoMascota>();

        public IActionResult Index()
        {
            return View(productos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ProductoMascota producto)
        {
            if (ModelState.IsValid)
            {
                producto.Id = productos.Count + 1;
                productos.Add(producto);
                return RedirectToAction("Index");
            }
            return View(producto);
        }
    }
}
