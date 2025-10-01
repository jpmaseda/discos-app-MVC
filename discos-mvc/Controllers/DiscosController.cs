using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using negocio;
using dominio;

namespace discos_mvc.Controllers
{
    public class DiscosController : Controller
    {
        // GET: DiscosController
        public ActionResult Index(string filtro)
        {
            DiscoNegocio negocio = new DiscoNegocio();
            var discos = negocio.listar();
            if (!string.IsNullOrEmpty(filtro)) {
                discos = discos.FindAll(d => d.Titulo.ToUpper().Contains(filtro.ToUpper()));
            }
            ViewBag.filtro = filtro;
            return View(discos);
        }

        // GET: DiscosController/Details/5
        public ActionResult Details(int id)
        {
            DiscoNegocio negocio = new DiscoNegocio();
            var disco = negocio.listar().Find(d => d.Id == id);
            return View(disco);
        }

        // GET: DiscosController/Create
        public ActionResult Create()
        {
            EstiloNegocio estiloNegocio = new EstiloNegocio();
            var estilos = estiloNegocio.listar();
            ViewBag.Estilos = new SelectList(estilos, "Id", "Descripcion");
            TipoEdicionNegocio edicionNegocio = new TipoEdicionNegocio();
            var edicion = edicionNegocio.listar();
            ViewBag.Ediciones = new SelectList(edicion, "Id", "Descripcion");
            return View();
        }

        // POST: DiscosController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Disco disco)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(disco);
                }
                DiscoNegocio negocio = new DiscoNegocio();
                negocio.agregar(disco);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DiscosController/Edit/5
        public ActionResult Edit(int id)
        {
            DiscoNegocio negocio = new DiscoNegocio();
            var disco = negocio.listar().Find(d => d.Id == id);
            EstiloNegocio estiloNegocio = new EstiloNegocio();
            var estilos = estiloNegocio.listar();
            ViewBag.Estilos = new SelectList(estilos, "Id", "Descripcion", disco.Estilo.Id);
            TipoEdicionNegocio edicionNegocio = new TipoEdicionNegocio();
            var edicion = edicionNegocio.listar();
            ViewBag.Ediciones = new SelectList(edicion, "Id", "Descripcion", disco.TipoEdicion.Id);
            return View(disco);
        }

        // POST: DiscosController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Disco disco)
        {
            try
            {
                DiscoNegocio negocio = new DiscoNegocio();
                negocio.modificar(disco);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: DiscosController/Delete/5
        public ActionResult Delete(int id)
        {
            DiscoNegocio negocio = new DiscoNegocio();
            var disco = negocio.listar().Find(d => d.Id == id);
            return View(disco);
        }

        // POST: DiscosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Disco disco)
        {
            try
            {
                DiscoNegocio negocio = new DiscoNegocio();
                negocio.eliminar(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
