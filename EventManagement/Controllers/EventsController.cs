using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventManagement.Data;
using EventManagement.Models;

namespace EventManagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public EventsController(AppDbContext db) => _db = db;

        [HttpGet]
        public IActionResult GetAll() =>
            Ok(_db.Events.Include(e => e.Participants).ToList());

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Create(Event newEvent)
        {
            _db.Events.Add(newEvent);
            _db.SaveChanges();
            return CreatedAtAction(nameof(GetById), new { id = newEvent.Id }, newEvent);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var ev = _db.Events.Include(e => e.Participants).FirstOrDefault(e => e.Id == id);
            return ev == null ? NotFound() : Ok(ev);
        }

        [Authorize]
        [HttpPost("{id}/register")]
        public IActionResult RegisterParticipant(int id, Participant participant)
        {
            var ev = _db.Events.Include(e => e.Participants).FirstOrDefault(e => e.Id == id);
            if (ev == null) return NotFound();
            if (ev.Participants.Count >= ev.Capacity) return BadRequest("Event is full.");

            participant.EventId = id;
            participant.RegisteredAt = DateTime.UtcNow;
            _db.Participants.Add(participant);
            _db.SaveChanges();
            return Ok(participant);
        }
    }
}