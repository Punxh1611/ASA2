using ASA2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static ASA2.Models.ArtistMetadata;

namespace ASA2.Controllers
{
    public class ArtistController : Controller
    {
        public readonly CustomContext Dbcontext;

        public ArtistController(CustomContext dbContext)
        {
            Dbcontext = dbContext;
        }
        public IActionResult Index(string? searchName)
        {
            var query = Dbcontext.Artists
                .Where(a => !a.IsDelete);

            if (!string.IsNullOrWhiteSpace(searchName))
                query = query.Where(a => a.Name.Contains(searchName.Trim()));

            ViewData["SearchName"] = searchName;
            return View(query.ToList());

        }
        public IActionResult Create()
        {
            Artist artist = new Artist();
            return View("Create", artist);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Artist artist)
        {
            artist.Create();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            Artist artist = Dbcontext.Artists
                .Where(a => a.Id == id && !a.IsDelete)
                .FirstOrDefault();
            if (artist == null)
            {
                return NotFound();
            }
            return View("Edit", artist);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Artist artist)
        {
            artist.Edit();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            Artist artist = Dbcontext.Artists
                .Where(a => a.Id == id && !a.IsDelete)
                .FirstOrDefault();
            if (artist == null)
            {
                return NotFound();
            
            }
            else
            {
                artist.Delete();
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
