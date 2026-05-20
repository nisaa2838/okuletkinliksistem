using okuletkinliksistem.Models;
using System.Collections.Generic;
using System.Linq;

namespace okuletkinliksistem.Data
{
    public class InMemoryEventRepository
    {
        private readonly List<Event> _events = new List<Event>();
        private int _nextId = 1;

        public InMemoryEventRepository()
        {
            // örnek etkinlikler (Türkçe)
            Add(new Event { Title = "Müze Gezisi", Description = "Şehir müzesine gezi.", Date = System.DateTime.Today.AddDays(14), Location = "Şehir Müzesi", Capacity = 30 });
            Add(new Event { Title = "Futbol Turnuvası", Description = "Okullar arası dostluk turnuvası.", Date = System.DateTime.Today.AddDays(30), Location = "Okul Stadyumu", Capacity = 50 });
        }

        public IEnumerable<Event> GetAll() => _events.OrderBy(e => e.Date);

        public Event Get(int id) => _events.FirstOrDefault(e => e.Id == id);

        public Event Add(Event ev)
        {
            ev.Id = _nextId++;
            _events.Add(ev);
            return ev;
        }

        public bool RegisterParticipant(int eventId, Participant p)
        {
            var ev = Get(eventId);
            if (ev == null) return false;
            if (ev.Participants.Count >= ev.Capacity) return false;
            p.Id = ev.Participants.Count + 1;
            ev.Participants.Add(p);
            return true;
        }
    }
}
