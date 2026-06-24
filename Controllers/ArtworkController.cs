using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Museum_Management_System.Data;
using Museum_Management_System.Models;


namespace Museum_Management_System.Controllers
{
    public class ArtworkController : Controller
    {
        private readonly MuseumContext _context;

        public ArtworkController(MuseumContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var artworks = _context.Artworks
                .Include(a => a.Artist)
                .Include(a => a.Gallery)
                .ToList();

            return View(artworks);
        }

      //  [Authorize(Roles = "admin")]
        public IActionResult Create()
        {
              ViewBag.Artists = _context.Artists.ToList();
              ViewBag.Galleries = _context.Galleries.ToList();

            if (HttpContext.Session.GetString("Role") != "admin")
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Artwork model, IFormFile ImageFile)
        {
            if (HttpContext.Session.GetString("Role") != "admin")
            {
                return RedirectToAction("Login", "Auth");
            }
            try
            {
                if (ImageFile != null)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    model.ImagePath = "/images/" + fileName;
                }

                _context.Artworks.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }
            catch (Exception ex) 
            {
                ViewBag.Error = ex.Message;
                return View();
            }
            
        }

        public IActionResult Edit(int id)
        {
            ViewBag.Artists = _context.Artists.ToList();
            ViewBag.Galleries = _context.Galleries.ToList();

            var artwork = _context.Artworks.Find(id);
            return View(artwork);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Artwork model, IFormFile ImageFile)
        {
            var artwork = await _context.Artworks.FindAsync(model.ArtworkId);

            if (artwork == null)
                return NotFound();

            artwork.Title = model.Title;
            artwork.Year = model.Year;
            artwork.Description = model.Description;
            artwork.ArtistId = model.ArtistId;
            artwork.GalleryId = model.GalleryId;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                artwork.ImagePath = "/images/" + fileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        /*   [HttpPost]
           public async Task<IActionResult> Edit(Artwork model, IFormFile ImageFile)
           {
               var artwork = await _context.Artworks.FindAsync(model.ArtworkId);

               if (artwork == null)
                   return NotFound();

               artwork.Title = model.Title;
               artwork.Artist = model.Artist;
               artwork.Description = model.Description;

               if (ImageFile != null && ImageFile.Length > 0)
               {
                   string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                   string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                   using (var stream = new FileStream(path, FileMode.Create))
                   {
                       await ImageFile.CopyToAsync(stream);
                   }

                   artwork.ImagePath = "/images/" + fileName;
               }

               await _context.SaveChangesAsync();

               return RedirectToAction("Index");
           }*/

        public IActionResult Delete(int id)
        {
            var artwork = _context.Artworks.Find(id);
            return View(artwork);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var artwork = _context.Artworks.Find(id);

            if (artwork == null)
                return NotFound();

            _context.Artworks.Remove(artwork);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        /* public IActionResult Index()
           {
               var artworks = _context.Artworks
                   .Include(a => a.Artist)
                   .Include(a => a.Gallery)
                   .ToList();

               return View(artworks);
           }

        public IActionResult Create()
        {
            ViewBag.Artists = _context.Artists.ToList();
            ViewBag.Galleries = _context.Galleries.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Artwork artwork)
        {
            _context.Artworks.Add(artwork);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var artwork = _context.Artworks.Find(id);
            if (artwork == null)
                return NotFound();

            return View(artwork);
        }

        [HttpPost]
        public IActionResult Edit(Artwork artwork)
        {
            _context.Artworks.Update(artwork);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var artwork = _context.Artworks.Find(id);
            if (artwork == null)
                return NotFound();

            return View(artwork);
        }


        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var artwork = _context.Artworks.Find(id);
            _context.Artworks.Remove(artwork);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }*/
    }
}
