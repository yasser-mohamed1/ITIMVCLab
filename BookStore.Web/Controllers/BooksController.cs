using BookStore.Web.Managers;
using BookStore.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Web.Controllers
{
    public class BooksController : Controller
    {
        private readonly BookManager _bookManager = new();

        public IActionResult Index()
        {
            var viewModel = _bookManager.GetIndexViewModel();
            return View(viewModel);
        }

        public IActionResult Details(int id)
        {
            var book = _bookManager.GetDetails(id);
            if (book == null) return NotFound();

            return View(book);
        }

        [HttpGet]
        public IActionResult Add()
        {
            var viewModel = _bookManager.GetFormForAdd();
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Add(BookFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                SaveUploadedFiles(viewModel);
                _bookManager.Add(viewModel);
                return RedirectToAction("Index");
            }
            
            viewModel.Authors = _bookManager.GetIndexViewModel().Categories;
            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel = _bookManager.GetFormForEdit(id);
            if (viewModel == null) return NotFound();

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(BookFormViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                SaveUploadedFiles(viewModel);
                _bookManager.Update(viewModel);
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        public IActionResult Delete(int id)
        {
            _bookManager.Delete(id);
            return RedirectToAction("Index");
        }

        private void SaveUploadedFiles(BookFormViewModel viewModel)
        {
            if (viewModel.Files == null || viewModel.Files.Count == 0) return;

            foreach (var file in viewModel.Files)
            {
                string uniquFileName = Guid.NewGuid().ToString() + file.FileName;
                string uploadPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot", "images", "ProductAttachments",
                    uniquFileName);

                var fileStream = new FileStream(uploadPath, FileMode.Create);
                file.CopyTo(fileStream);
                fileStream.Close();

                viewModel.ImagePaths.Add(Path.Combine("images", "ProductAttachments", uniquFileName));
            }
        }
    }
}

