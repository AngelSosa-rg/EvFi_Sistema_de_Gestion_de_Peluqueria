using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EvFi_Sistema_de_Gestión_de_Peluquería.Models;
using EvFi_Sistema_de_Gestión_de_Peluquería.Data;

public class EstilistasController : Controller
{
    private readonly ApplicationDbContext _context;

    public EstilistasController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Estilistas
    public async Task<IActionResult> Index()
    {
        return View(await _context.Estilistas
            .OrderBy(e => e.Nombre)
            .ToListAsync());
    }

    // GET: Estilistas/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estilista = await _context.Estilistas
            .Include(e => e.Citas)
            .FirstOrDefaultAsync(m => m.EstilistaId == id);

        if (estilista == null)
        {
            return NotFound();
        }

        return View(estilista);
    }

    // GET: Estilistas/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Estilistas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("EstilistaId,Nombre,Especialidad,Telefono,Horario")] EstilistasModel estilista)
    {
        if (ModelState.IsValid)
        {
            _context.Add(estilista);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        return View(estilista);
    }

    // GET: Estilistas/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estilista = await _context.Estilistas.FindAsync(id);

        if (estilista == null)
        {
            return NotFound();
        }

        return View(estilista);
    }

    // POST: Estilistas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("EstilistaId,Nombre,Especialidad,Telefono,Horario")] EstilistasModel estilista)
    {
        if (id != estilista.EstilistaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(estilista);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EstilistasModelExists(estilista.EstilistaId))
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

        return View(estilista);
    }

    // GET: Estilistas/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var estilista = await _context.Estilistas
            .Include(e => e.Citas)
            .FirstOrDefaultAsync(m => m.EstilistaId == id);

        if (estilista == null)
        {
            return NotFound();
        }

        return View(estilista);
    }

    // POST: Estilistas/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var estilista = await _context.Estilistas
            .Include(e => e.Citas)
            .FirstOrDefaultAsync(e => e.EstilistaId == id);

        if (estilista == null)
        {
            return NotFound();
        }

        if (estilista.Citas.Any())
        {
            ModelState.AddModelError("", "No se puede eliminar este estilista porque tiene citas registradas.");
            return View(estilista);
        }

        _context.Estilistas.Remove(estilista);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool EstilistasModelExists(int id)
    {
        return _context.Estilistas.Any(e => e.EstilistaId == id);
    }
}