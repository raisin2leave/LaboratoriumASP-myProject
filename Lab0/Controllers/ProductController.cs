using Lab0.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab0.Controllers;

public class ProductController(IProductService service) : Controller
{
    // GET
    public IActionResult Index()
    {
        return View(service.GetProducts());
    }

    [HttpGet]   // wyświetlenie formularza dodania obiektu
    public IActionResult Create()
    {
        return View();
    }
    
    [HttpPost] //odbior danych obiektu i zapisanie do bazy
    public IActionResult Create(Product model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        service.AddProduct(model);
        return RedirectToAction("Index");   // przejdź do listy obiektów
    }

    public IActionResult Details(int id)
    {
        var product = service.GetProductById(id);
        if (product is not null)
        {
            return View(product);
        }
        else
        {
            return NotFound();
        }
    }
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = service.GetProductById(id);
        if (product is not null)
        {
            return View(product);
        }
        else
        {
            return NotFound();
        }
    }

    [HttpPost]
    public IActionResult Edit(Product model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        // aktualizacja obiektu
        service.UpdateProduct(model);
        return RedirectToAction("Index"); 
    }
    
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var product = service.GetProductById(id);
        if (product is not null)
        {
            return View(product);
        }
        else
        {
            return NotFound();
        }
    }

    [HttpPost]
    public IActionResult DeleteConfirm(int id)
    {
        service.DeleteProductById(id);
        return RedirectToAction("Index");
    }
    
    
}