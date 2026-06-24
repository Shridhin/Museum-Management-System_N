using Microsoft.AspNetCore.Mvc;
using Museum_Management_System.Data;
using Museum_Management_System.Models;
using System.Linq;

namespace Museum_Management_System.Controllers
{
    public class GalleryController : Controller
    {
        private readonly MuseumContext _context;

        public GalleryController(MuseumContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var galleries = _context.Galleries.ToList();
            return View(galleries);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Gallery model, IFormFile ImageFile)
        {
            try
            {
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    model.ImagePath = "/images/" + fileName;
                }

                _context.Galleries.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }

        }

        /*public IActionResult Create(Gallery gallery)
          {
              _context.Galleries.Add(gallery);
              _context.SaveChanges();
              return RedirectToAction("Index");
          }*/

        public IActionResult Edit(int id)
        {
            var gallery = _context.Galleries.Find(id);

            if (gallery == null)
                return NotFound();

            return View(gallery);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Gallery model, IFormFile ImageFile)
        {
            var gallery = await _context.Galleries.FindAsync(model.GalleryId);

            if (gallery == null) return NotFound();

            gallery.Name = model.Name;
            gallery.Location = model.Location;
            gallery.Description = model.Description;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                gallery.ImagePath = "/images/" + fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        /*public IActionResult Edit(Gallery gallery)
          {
              _context.Galleries.Update(gallery);
              _context.SaveChanges();
              return RedirectToAction("Index");
          }*/

        public IActionResult Delete(int id)
        {
            var gallery = _context.Galleries.Find(id);

            if (gallery == null)
                return NotFound();

            return View(gallery);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeleteConfirmed(int GalleryId)
        {
            var gallery = _context.Galleries.Find(GalleryId);

            if (gallery == null)
                return NotFound();

            _context.Galleries.Remove(gallery);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


    }
}
