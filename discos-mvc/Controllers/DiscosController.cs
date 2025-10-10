using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using negocio;
using dominio;

namespace discos_mvc.Controllers
{
    public class DiscosController : Controller
    {
        private DiscoNegocio _negocio;
        private EstiloNegocio _estiloNegocio;
        private TipoEdicionNegocio _edicionNegocio;
        public DiscosController(DiscoNegocio negocio, EstiloNegocio estiloNegocio, TipoEdicionNegocio edicionNegocio)
        {
            _negocio = negocio;
            _estiloNegocio = estiloNegocio;
            _edicionNegocio = edicionNegocio;
        }

        // GET: DiscosController
        public ActionResult Index(string filtro)
        {
            var discos = _negocio.listar();
            if (!string.IsNullOrEmpty(filtro)) {
                discos = discos.FindAll(d => d.Titulo.ToUpper().Contains(filtro.ToUpper()));
            }
            ViewBag.filtro = filtro;
            return View(discos);
        }

        // GET: DiscosController/Details/5
        public ActionResult Details(int id)
        {
            var disco = _negocio.listar().Find(d => d.Id == id);
            return View(disco);
        }

        // GET: DiscosController/Create
        public ActionResult Create()
        {
            var estilos = _estiloNegocio.listar();
            ViewBag.Estilos = new SelectList(estilos, "Id", "Descripcion");
            var edicion = _edicionNegocio.listar();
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
                _negocio.agregar(disco);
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
            var disco = _negocio.listar().Find(d => d.Id == id);
            var estilos = _estiloNegocio.listar();
            ViewBag.Estilos = new SelectList(estilos, "Id", "Descripcion", disco.Estilo.Id);
            var edicion = _edicionNegocio.listar();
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
                _negocio.modificar(disco);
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
            var disco = _negocio.listar().Find(d => d.Id == id);
            return View(disco);
        }

        // POST: DiscosController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Disco disco)
        {
            try
            {
                _negocio.eliminar(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
