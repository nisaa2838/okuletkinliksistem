using Microsoft.AspNetCore.Mvc;
using okuletkinliksistem.Data;
using okuletkinliksistem.Models;

namespace okuletkinliksistem.Controllers
{
    public class EventsController : Controller
    {
        private readonly InMemoryEventRepository _repo;

        public EventsController(InMemoryEventRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var events = _repo.GetAll();
            return View(events);
        }

        public IActionResult Details(int id)
        {
            var ev = _repo.Get(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        public IActionResult Create()
        {
            return View(new Event { Date = System.DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Event model)
        {
            if (!ModelState.IsValid) return View(model);
            _repo.Add(model);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Register(int id)
        {
            var ev = _repo.Get(id);
            if (ev == null) return NotFound();
            ViewBag.EventTitle = ev.Title;
            return View(new Participant());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(int id, Participant p)
        {
            var ev = _repo.Get(id);
            if (ev == null) return NotFound();
            if (!ModelState.IsValid) { ViewBag.EventTitle = ev.Title; return View(p); }
            var ok = _repo.RegisterParticipant(id, p);
            if (!ok)
            {
                ModelState.AddModelError(string.Empty, "Etkinlik dolu veya kayıt yapılamıyor.");
                ViewBag.EventTitle = ev.Title;
                return View(p);
            }
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
