using BookStore.Web.Managers;
using BookStore.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly CategoryManager _categoryManager = new();

        public IActionResult Index()
        {
            var viewModel = _categoryManager.GetIndexViewModel();
            return View(viewModel);
        }

        public IActionResult Details(int id)
        {
            var category = _categoryManager.GetDetails(id);
            if (category == null) return NotFound();

            return View(category);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(CategoryFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _categoryManager.Add(viewModel);
                return RedirectToAction("Index");
            }
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel = _categoryManager.GetFormForEdit(id);
            if (viewModel == null) return NotFound();

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(CategoryFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                _categoryManager.Update(viewModel);
                return RedirectToAction("Index");
            }
            return View(viewModel);
        }

        public IActionResult Delete(int id)
        {
            _categoryManager.Delete(id);
            return RedirectToAction("Index");
        }
    }
}
