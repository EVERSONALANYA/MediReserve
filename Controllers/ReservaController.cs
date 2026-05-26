using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediReserve.Web.Data;
using MediReserve.Web.Models.Entities;

namespace MediReserve.Web.Controllers
{
    [Authorize]  // ← El atributo va AQUÍ, antes de la clase
    public class ReservaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReservaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reserva/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Medicos = await _context.Medicos
                .Include(m => m.Especialidad)
                .Where(m => m.Activo)
                .ToListAsync();
            return View();
        }

        // POST: Reserva/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Reserva reserva)
        {
            // Verificar disponibilidad del horario
            var existe = await _context.Reservas
                .AnyAsync(r => r.MedicoId == reserva.MedicoId
                            && r.FechaTurno == reserva.FechaTurno
                            && r.HoraTurno == reserva.HoraTurno
                            && r.Estado == "Confirmada");

            if (existe)
            {
                ModelState.AddModelError("", "El horario seleccionado ya no está disponible");
                ViewBag.Medicos = await _context.Medicos.Include(m => m.Especialidad).Where(m => m.Activo).ToListAsync();
                return View(reserva);
            }

            if (ModelState.IsValid)
            {
                // Generar código único corto
                string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                string codigoReserva = $"RES-{timestamp}";
                while (await _context.Reservas.AnyAsync(r => r.CodigoReserva == codigoReserva))
                {
                    timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    codigoReserva = $"RES-{timestamp}";
                }

                reserva.CodigoReserva = codigoReserva;
                reserva.FechaReserva = DateTime.Now;
                reserva.Estado = "Confirmada";

                _context.Add(reserva);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"✅ ¡Reserva completada! Código: {reserva.CodigoReserva}";
                return RedirectToAction(nameof(Create));
            }

            ViewBag.Medicos = await _context.Medicos.Include(m => m.Especialidad).Where(m => m.Activo).ToListAsync();
            return View(reserva);
        }

        // GET: Reserva/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var reserva = await _context.Reservas
                .Include(r => r.Paciente)
                .Include(r => r.Medico)
                .ThenInclude(m => m.Especialidad)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (reserva == null) return NotFound();
            return View(reserva);
        }

        // GET: Reserva/MisReservas
        public async Task<IActionResult> MisReservas()
        {
            var reservas = await _context.Reservas
                .Include(r => r.Paciente)
                .Include(r => r.Medico)
                .ThenInclude(m => m.Especialidad)
                .OrderByDescending(r => r.FechaTurno)
                .ToListAsync();
            return View(reservas);
        }

        // GET: Reserva/GetHorariosDisponibles
        [HttpGet]
        public async Task<JsonResult> GetHorariosDisponibles(int medicoId, DateTime fecha)
        {
            int diaSemana = (int)fecha.DayOfWeek;
            if (diaSemana == 0) diaSemana = 7;

            var horario = await _context.HorariosMedicos
                .FirstOrDefaultAsync(h => h.MedicoId == medicoId && h.DiaSemana == diaSemana);

            if (horario == null)
                return Json(new List<string>());

            var horariosDisponibles = new List<string>();
            var horaActual = horario.HoraInicio;
            var duracion = TimeSpan.FromMinutes(horario.DuracionTurnoMinutos);

            while (horaActual < horario.HoraFin)
            {
                horariosDisponibles.Add(horaActual.ToString(@"hh\:mm"));
                horaActual = horaActual.Add(duracion);
            }

            var horariosOcupados = await _context.Reservas
                .Where(r => r.MedicoId == medicoId
                         && r.FechaTurno == fecha
                         && r.Estado == "Confirmada")
                .Select(r => r.HoraTurno.ToString(@"hh\:mm"))
                .ToListAsync();

            var disponibles = horariosDisponibles.Except(horariosOcupados).ToList();
            return Json(disponibles);
        }

        // POST: Reserva/Cancel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, string motivo)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null) return NotFound();

            if (reserva.FechaTurno.Add(reserva.HoraTurno) < DateTime.Now.AddHours(2))
            {
                TempData["Error"] = "No se puede cancelar con menos de 2 horas de anticipación";
                return RedirectToAction("Details", new { id });
            }

            if (reserva.Estado == "Cancelada")
            {
                TempData["Error"] = "La reserva ya fue cancelada";
                return RedirectToAction("Details", new { id });
            }

            reserva.Estado = "Cancelada";
            reserva.MotivoCancelacion = motivo;
            reserva.FechaCancelacion = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Reserva cancelada correctamente";
            return RedirectToAction("Details", new { id });
        }
    }
}