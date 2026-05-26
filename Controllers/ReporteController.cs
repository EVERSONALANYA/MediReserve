using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediReserve.Web.Data;
using Microsoft.AspNetCore.Authorization;
namespace MediReserve.Web.Controllers
{

    [Authorize(Roles = "Administrador")]  // ← El atributo va AQUÍ, antes de la clase
    public class ReporteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReporteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalReservas = await _context.Reservas.CountAsync();
            ViewBag.ReservasConfirmadas = await _context.Reservas.CountAsync(r => r.Estado == "Confirmada");
            ViewBag.ReservasCanceladas = await _context.Reservas.CountAsync(r => r.Estado == "Cancelada");
            ViewBag.TotalPacientes = await _context.Pacientes.CountAsync();
            ViewBag.TotalMedicos = await _context.Medicos.CountAsync();

            // Obtener datos sin formatear (solo año y mes)
            var reservasAgrupadas = await _context.Reservas
                .Where(r => r.FechaTurno >= DateTime.Now.AddMonths(-6))
                .GroupBy(r => new { r.FechaTurno.Year, r.FechaTurno.Month })
                .Select(g => new { g.Key.Year, g.Key.Month, Cantidad = g.Count() })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToListAsync();

            // Formatear en memoria (esto ya es LINQ to Objects, no hay problema)
            var reservasPorMes = reservasAgrupadas
                .Select(x => new { Mes = $"{x.Year}-{x.Month:D2}", Cantidad = x.Cantidad })
                .ToList();

            ViewBag.ReservasPorMes = reservasPorMes;
            return View();
        }
    }
}