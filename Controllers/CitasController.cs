using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EvFi_Sistema_de_Gestión_de_Peluquería.Data;
using EvFi_Sistema_de_Gestión_de_Peluquería.Models;

public class CitasController : Controller
{
    private readonly ApplicationDbContext _context;

    public CitasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Citas
    public async Task<IActionResult> Index()
    {
        var citas = _context.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Estilista)
            .Include(c => c.Servicio);

        return View(await citas.ToListAsync());
    }

    // GET: Citas/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Estilista)
            .Include(c => c.Servicio)
            .FirstOrDefaultAsync(m => m.CitaId == id);

        if (cita == null)
        {
            return NotFound();
        }

        return View(cita);
    }

    // GET: Citas/Create
    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    // POST: Citas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CitaId,ClienteId,EstilistaId,ServicioId,Fecha")] CitasModel cita)
    {
        if (ModelState.IsValid)
        {
            _context.Add(cita);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        CargarListas(cita.ClienteId, cita.EstilistaId, cita.ServicioId);
        return View(cita);
    }

    // GET: Citas/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas.FindAsync(id);

        if (cita == null)
        {
            return NotFound();
        }

        CargarListas(cita.ClienteId, cita.EstilistaId, cita.ServicioId);
        return View(cita);
    }

    // POST: Citas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CitaId,ClienteId,EstilistaId,ServicioId,Fecha")] CitasModel cita)
    {
        if (id != cita.CitaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cita);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitasModelExists(cita.CitaId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        CargarListas(cita.ClienteId, cita.EstilistaId, cita.ServicioId);
        return View(cita);
    }

    // GET: Citas/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Estilista)
            .Include(c => c.Servicio)
            .FirstOrDefaultAsync(m => m.CitaId == id);

        if (cita == null)
        {
            return NotFound();
        }

        return View(cita);
    }

    // POST: Citas/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _context.Citas.FindAsync(id);

        if (cita != null)
        {
            _context.Citas.Remove(cita);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private void CargarListas(int? clienteId = null, int? estilistaId = null, int? servicioId = null)
    {
        ViewData["ClienteId"] = new SelectList(
            _context.Clientes.OrderBy(c => c.Nombre),
            "ClienteId",
            "Nombre",
            clienteId
        );

        ViewData["EstilistaId"] = new SelectList(
            _context.Estilistas.OrderBy(e => e.Nombre),
            "EstilistaId",
            "Nombre",
            estilistaId
        );

        ViewData["ServicioId"] = new SelectList(
            _context.Servicios.OrderBy(s => s.Nombre),
            "ServicioId",
            "Nombre",
            servicioId
        );
    }

    private bool CitasModelExists(int id)
    {
        return _context.Citas.Any(e => e.CitaId == id);
    }
}