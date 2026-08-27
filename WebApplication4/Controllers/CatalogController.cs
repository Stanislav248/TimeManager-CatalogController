using Microsoft.AspNetCore.Mvc;

namespace WebApplication4.Controllers
{
    [Route("catalog")]
    public class CatalogController : Controller
    {
        [HttpGet("{category}/filter")]
        public IActionResult Filter(string category, decimal? minPrice, decimal? maxPrice)
        {
            ViewBag.Category = category;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;

            return View();
        }
    }
}
