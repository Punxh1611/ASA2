using ASA2.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASA2.Controllers
{
    public class ArtistBandController : Controller
    {
        public readonly CustomContext Dbcontext;

        public ArtistBandController(CustomContext dbContext)
        {
            Dbcontext = dbContext;
        }
        public IActionResult Index(string? searchName)
        {
            var query = Dbcontext.Set<ArtistBand>()
                .Where(a => !a.IsDelete);

            if (!string.IsNullOrWhiteSpace(searchName))
                query = query.Where(a => a.Name.Contains(searchName.Trim()));

            ViewData["SearchName"] = searchName;
            return View(query.ToList());
            //List<ArtistBand> bands = Dbcontext.Set<ArtistBand>()
            //    .Where(a => !a.IsDelete)
            //    .ToList();
            //return View(bands);
        }
        public IActionResult Create()
        {
            return View(new ArtistBand());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ArtistBand band)
        {
            ModelState.Remove(nameof(ArtistBand.IdNavigation));

            if (!ModelState.IsValid)
            {
                return View(band);
            }
            band.Since = DateTime.Now;
            band.Create();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            ArtistBand artistband = Dbcontext.Set<ArtistBand>().FirstOrDefault(a => a.Id == id && !a.IsDelete);
            if (artistband == null)
            {
                return NotFound();
            }
            return View("Edit", artistband);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ArtistBand artistband)
        {
            artistband.Since = DateTime.Now;
            artistband.Edit();
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            ArtistBand artistband = Dbcontext.Set<ArtistBand>()
                .Where(a => a.Id == id && !a.IsDelete)
                .FirstOrDefault();
            if (artistband == null)
            {
                return NotFound();

            }
            else
            {
                artistband.Delete();
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
