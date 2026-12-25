using ASA2.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASA2.Controllers
{
    public class ArtistSoloController : Controller
    {
        private readonly CustomContext Dbcontext = new CustomContext();

        public IActionResult Index(string? searchName)
        {
            var query = Dbcontext.Set<ArtistSolo>()
                .Where(a => !a.IsDelete);

            if (!string.IsNullOrWhiteSpace(searchName))
                query = query.Where(a => a.Name.Contains(searchName.Trim()));

            ViewData["SearchName"] = searchName;
            return View(query.ToList());

            //List<ArtistSolo> solos = Dbcontext.Set<ArtistSolo>()
            //    .Where(a => !a.IsDelete)
            //    .ToList();
            //return View(solos);
        }   
        
        public IActionResult Create()
        {
            return View(new ArtistSolo());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ArtistSolo artist)
        {
            ModelState.Remove(nameof(ArtistSolo.IdNavigation));

            if (!ModelState.IsValid)
            {
                return View(artist);
            }
            artist.Create();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            ArtistSolo artistsolo = Dbcontext.Set<ArtistSolo>().FirstOrDefault(a => a.Id == id && !a.IsDelete);
            if (artistsolo == null)
            {
                return NotFound();
            }
            return View("Edit", artistsolo);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ArtistSolo artist)
        {
            artist.Edit();
            return RedirectToAction(nameof(Index));
        }
        
        [HttpPost]
        public IActionResult Delete(int id)
        {
            ArtistSolo artistsolo = Dbcontext.Set<ArtistSolo>()
                .Where(a => a.Id == id && !a.IsDelete)
                .FirstOrDefault();
            if (artistsolo == null)
            {
                return NotFound();

            }
            else
            {
                artistsolo.Delete();
                return RedirectToAction(nameof(Index));
            }
        }
    }
}