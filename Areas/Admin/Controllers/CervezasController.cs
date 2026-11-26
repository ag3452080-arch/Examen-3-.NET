using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TiendaWeb.Data;
using TiendaWeb.Models;

namespace TiendaWeb.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class CervezasController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public CervezasController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: Cervezas
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Cerveza.Include(c => c.Estilo);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Cervezas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cerveza = await _context.Cerveza
                .Include(c => c.Estilo)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cerveza == null)
            {
                return NotFound();
            }

            return View(cerveza);
        }

        // GET: Cervezas/Create
        public IActionResult Create()
        {
            ViewData["IdEstilo"] = new SelectList(_context.Estilos, "id", "nombre");
            return View();
        }

        // POST: Cervezas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,nombre,Alcohol,IdEstilo,Precio,UrlImagen")] Cerveza cerveza)
        {
            if (ModelState.IsValid)
            {
                var archivos = HttpContext.Request.Form.Files;
                if (archivos.Count > 0)
                {
                    cerveza.UrlImagen = GuardarImagen(archivos[0]);
                }

                _context.Add(cerveza);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdEstilo"] = new SelectList(_context.Estilos, "id", "nombre", cerveza.IdEstilo);
            return View(cerveza);
        }

        // GET: Cervezas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cerveza = await _context.Cerveza.FindAsync(id);
            if (cerveza == null)
            {
                return NotFound();
            }
            ViewData["IdEstilo"] = new SelectList(_context.Estilos, "id", "nombre", cerveza.IdEstilo);
            return View(cerveza);
        }

        // POST: Cervezas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,nombre,Alcohol,IdEstilo,Precio,UrlImagen")] Cerveza cerveza)
        {
            if (id != cerveza.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var archivos = HttpContext.Request.Form.Files;

                    
                    var cervezaBd = await _context.Cerveza.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

                    if (archivos.Count > 0)
                    {
                        
                        if (cervezaBd != null && !string.IsNullOrEmpty(cervezaBd.UrlImagen))
                        {
                            var rutaImagenActual = Path.Combine(
                                _hostEnvironment.WebRootPath,
                                cervezaBd.UrlImagen.TrimStart('/'));
                            if (System.IO.File.Exists(rutaImagenActual))
                            {
                                System.IO.File.Delete(rutaImagenActual);
                            }
                        }
                        cerveza.UrlImagen = GuardarImagen(archivos[0]);
                    }
                    else if (string.IsNullOrEmpty(cerveza.UrlImagen))
                    {

                        cerveza.UrlImagen = cervezaBd?.UrlImagen;
                    }

                    _context.Update(cerveza);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CervezaExists(cerveza.Id))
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
            ViewData["IdEstilo"] = new SelectList(_context.Estilos, "id", "nombre", cerveza.IdEstilo);
            return View(cerveza);
        }

        // GET: Cervezas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cerveza = await _context.Cerveza
                .Include(c => c.Estilo)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cerveza == null)
            {
                return NotFound();
            }

            return View(cerveza);
        }

        // POST: Cervezas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cerveza = await _context.Cerveza.FindAsync(id);
            if (cerveza != null)
            {

                if (!string.IsNullOrEmpty(cerveza.UrlImagen))
                {
                    var rutaImagen = Path.Combine(
                        _hostEnvironment.WebRootPath,
                        cerveza.UrlImagen.TrimStart('/'));
                    if (System.IO.File.Exists(rutaImagen))
                    {
                        System.IO.File.Delete(rutaImagen);
                    }
                }
                _context.Cerveza.Remove(cerveza);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CervezaExists(int id)
        {
            return _context.Cerveza.Any(e => e.Id == id);
        }


        private string GuardarImagen(IFormFile archivo)
        {
            string nombreArchivo = Guid.NewGuid().ToString();
            string carpeta = Path.Combine(_hostEnvironment.WebRootPath, "imagenes", "cervezas");
            Directory.CreateDirectory(carpeta);

            string extension = Path.GetExtension(archivo.FileName);
            string rutaCompleta = Path.Combine(carpeta, nombreArchivo + extension);

            using (var fileStream = new FileStream(rutaCompleta, FileMode.Create))
            {
                archivo.CopyTo(fileStream);
            }

            return "/imagenes/cervezas/" + nombreArchivo + extension;
        }
    }
}
