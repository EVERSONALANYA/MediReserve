using MediReserve.Web.Data;
using MediReserve.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediReserve.Web.Controllers
{

    [Authorize(Roles = "Administrador")]  // ← El atributo va AQUÍ, antes de la clase
    public class PacienteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PacienteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Paciente
        public async Task<IActionResult> Index()
        {
            var pacientes = await _context.Pacientes.Where(p => p.Activo).ToListAsync();
            return View(pacientes);
        }

        // GET: Paciente/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id && p.Activo);
            if (paciente == null) return NotFound();
            return View(paciente);
        }

        // GET: Paciente/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Paciente/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Paciente paciente)
        {
            if (ModelState.IsValid)
            {
                paciente.FechaRegistro = DateTime.Now;
                paciente.Activo = true;
                _context.Add(paciente);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Paciente registrado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            return View(paciente);
        }

        // GET: Paciente/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente == null) return NotFound();
            return View(paciente);
        }

        // POST: Paciente/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Paciente paciente)
        {
            if (id != paciente.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(paciente);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Paciente actualizado";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PacienteExists(paciente.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(paciente);
        }

        // GET: Paciente/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var paciente = await _context.Pacientes.FirstOrDefaultAsync(p => p.Id == id && p.Activo);
            if (paciente == null) return NotFound();
            return View(paciente);
        }

        // POST: Paciente/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var paciente = await _context.Pacientes.FindAsync(id);
            if (paciente != null)
            {
                paciente.Activo = false; // baja lógica
                await _context.SaveChangesAsync();
                TempData["Success"] = "Paciente eliminado (baja lógica)";
            }
            return RedirectToAction(nameof(Index));
        }

        // ==================== NUEVOS MÉTODOS PARA RESERVAS ====================

        // GET: Paciente/Buscar?term=xxx
        [HttpGet]
        public async Task<IActionResult> Buscar(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
                return Json(new List<object>());

            var pacientes = await _context.Pacientes
                .Where(p => p.Activo && (p.Nombre.Contains(term) || p.Apellido.Contains(term) || p.DNI.Contains(term)))
                .Select(p => new { p.Id, p.Nombre, p.Apellido, p.DNI })
                .Take(10)
                .ToListAsync();

            return Json(pacientes);
        }

        // POST: Paciente/CreateAjax (para crear desde modal)
        [HttpPost]
        public async Task<IActionResult> CreateAjax([FromBody] Paciente paciente)
        {
            if (paciente == null)
                return Json(new { success = false, mensaje = "Datos inválidos" });

            if (string.IsNullOrWhiteSpace(paciente.Nombre) || string.IsNullOrWhiteSpace(paciente.Apellido) || string.IsNullOrWhiteSpace(paciente.DNI))
                return Json(new { success = false, mensaje = "Nombre, Apellido y DNI son requeridos" });

            // Verificar si ya existe un paciente con el mismo DNI
            if (await _context.Pacientes.AnyAsync(p => p.DNI == paciente.DNI))
                return Json(new { success = false, mensaje = "Ya existe un paciente con ese DNI" });

            paciente.FechaRegistro = DateTime.Now;
            paciente.Activo = true;
            _context.Add(paciente);
            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                id = paciente.Id,
                nombreCompleto = $"{paciente.Nombre} {paciente.Apellido}",
                dni = paciente.DNI
            });
        }

        private bool PacienteExists(int id)
        {
            return _context.Pacientes.Any(e => e.Id == id);
        }
    }
}