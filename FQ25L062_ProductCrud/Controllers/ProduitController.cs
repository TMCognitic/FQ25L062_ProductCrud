using FQ25L062_ProductCrud.Bll.Entities;
using FQ25L062_ProductCrud.Bll.Repositories;
using FQ25L062_ProductCrud.Models.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FQ25L062_ProductCrud.Controllers
{
    public class ProduitController : Controller
    {
        private readonly IProduitRepository _produitRepository;

        public ProduitController(IProduitRepository produitRepository)
        {
            _produitRepository = produitRepository;
        }

        // GET: ProduitController
        public ActionResult Index()
        {
            return View(_produitRepository.Get());
        }

        // GET: ProduitController/Details/5
        public ActionResult Details(int id)
        {
            Produit? produit = _produitRepository.Get(id);

            if (produit is null)
                return RedirectToAction("Index");

            return View(produit);
        }

        // GET: ProduitController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProduitController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CreerProduitForm form)
        {
            if(!ModelState.IsValid)
                return View(form);

            bool result = _produitRepository.Insert(new Produit(form.Nom, form.Prix));

            if (!result)
            {
                ModelState.AddModelError("", "Quelque chose ne s'est pas bien passé...");
                return View(form);
            }


            return RedirectToAction("Index");
        }

        // GET: ProduitController/Edit/5
        public ActionResult Edit(int id)
        {
            Produit? produit = _produitRepository.Get(id);
            if (produit is null)
                return RedirectToAction("Index");

            return View(new ChangerPrixForm() { Nom = produit.Nom, Prix = produit.Prix });
        }

        // POST: ProduitController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, ChangerPrixForm form)
        {
            if (!ModelState.IsValid)
                return View(form);

            bool result = _produitRepository.Update(id, new Produit(form.Nom, form.Prix));

            if (!result)
            {
                ModelState.AddModelError("", "Quelque chose ne s'est pas bien passé...");
                return View(form);
            }


            return RedirectToAction("Index");
        }

        // GET: ProduitController/Delete/5
        public ActionResult Delete(int id)
        {
            Produit? produit = _produitRepository.Get(id);
            if (produit is null)
                return RedirectToAction("Index");

            return View(produit);
        }

        // POST: ProduitController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            bool result = _produitRepository.Delete(id);

            if (!result)
            {
                ModelState.AddModelError("", "Quelque chose ne s'est pas bien passé...");
                return View(collection);
            }


            return RedirectToAction("Index");
        }
    }
}
