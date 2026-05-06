using Microsoft.AspNetCore.Mvc;

namespace WebApplication5.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public SliderController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }




        public IActionResult Index()
        {
            return View(_context.Sliders.ToList());
          
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Slider slider)
        {
            if (slider.ImageFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(slider.ImageFile.FileName);
                string path = Path.Combine(_env.WebRootPath, "uploads", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    slider.ImageFile.CopyTo(stream);
                }

                slider.ImageUrl = "/uploads/" + fileName;
            }

            _context.Sliders.Add(slider);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Update(int id)
        {
            return View(_context.Sliders.Find(id));
        }

        [HttpPost]
        public IActionResult Update(Slider slider)
        {

            if (slider.ImageFile != null)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(slider.ImageFile.FileName);
                string path = Path.Combine(_env.WebRootPath, "uploads", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    slider.ImageFile.CopyTo(stream);
                }

                slider.ImageUrl = "/uploads/" + fileName;
            }

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var data = _context.Sliders.Find(id);
            _context.Sliders.Remove(data);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}

    

