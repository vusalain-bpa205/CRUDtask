using CRUD.DAL;
using CRUD.Extensions;
using CRUD.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUD.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {

        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;
        public SliderController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        public IActionResult Index()
        {
            List<Slider> sliders = _db.Sliders.ToList();
            return View(sliders);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Slider slider)
        {
            slider.ImgUrl = slider.ImageFile.SaveImage(_env, "uploads/slider");
            _db.Sliders.Add(slider);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));

        }
        [HttpPost]
        public IActionResult HardDelete(int id)
        {
            Slider slider = _db.Sliders.Find(id);
            _db.Sliders.Remove(slider);
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        public IActionResult SoftDelete(int id)
        {
            Slider slider = _db.Sliders.Find(id);
            slider.IsDeleted = true;
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));

        }

        [HttpPost]
        public IActionResult Restore(int id)
        {
            Slider slider = _db.Sliders.Find(id);
            slider.IsDeleted = false;
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));

        }

        public IActionResult Update(int id)
        {
            Slider slider = _db.Sliders.Find(id);
            return View(slider);
        }

        [HttpPost]
        public IActionResult Update(Slider slider)
        {
            Slider oldSlider = _db.Sliders.Find(slider.Id);

            oldSlider.Title = slider.Title;
            oldSlider.Description = slider.Description;
            return RedirectToAction(nameof(Index));
        }
    }
 

}