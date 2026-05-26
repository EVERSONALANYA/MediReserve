
using MediReserve.Web.Data;
using MediReserve.Web.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MediReserve.Web.Controllers
{
    [Authorize]  // ← El atributo va AQUÍ, antes de la clase
    public class MedicoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MedicoController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Medico
        public async Task<IActionResult> Index()
        {
            var medicos = await _context.Medicos
                .Include(m => m.Especialidad)
                .Where(m => m.Activo)
                .ToListAsync();
            return View(medicos);
        }

        // GET: Medico/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var medico = await _context.Medicos
                .Include(m => m.Especialidad)
                .Include(m => m.HorariosAtencion)
                .FirstOrDefaultAsync(m => m.Id == id && m.Activo);
            if (medico == null) return NotFound();
            return View(medico);
        }

        // GET: Medico/Create
        public IActionResult Create()
        {
            ViewBag.EspecialidadId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Especialidades, "Id", "Nombre");
            return View();
        }

        // POST: Medico/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medico medico)
        {
            if (ModelState.IsValid)
            {
                medico.Activo = true;
                _context.Add(medico);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Médico registrado exitosamente";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.EspecialidadId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Especialidades, "Id", "Nombre", medico.EspecialidadId);
            return View(medico);
        }

        // GET: Medico/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var medico = await _context.Medicos.FindAsync(id);
            if (medico == null) return NotFound();
            ViewBag.EspecialidadId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Especialidades, "Id", "Nombre", medico.EspecialidadId);
            return View(medico);
        }

        // POST: Medico/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medico medico)
        {
            if (id != medico.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medico);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Médico actualizado";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicoExists(medico.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.EspecialidadId = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(_context.Especialidades, "Id", "Nombre", medico.EspecialidadId);
            return View(medico);
        }

        // GET: Medico/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var medico = await _context.Medicos
                .Include(m => m.Especialidad)
                .FirstOrDefaultAsync(m => m.Id == id && m.Activo);
            if (medico == null) return NotFound();
            return View(medico);
        }

        // POST: Medico/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medico = await _context.Medicos.FindAsync(id);
            if (medico != null)
            {
                medico.Activo = false; // baja lógica
                await _context.SaveChangesAsync();
                TempData["Success"] = "Médico eliminado (baja lógica)";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool MedicoExists(int id) => _context.Medicos.Any(e => e.Id == id);
    }
}