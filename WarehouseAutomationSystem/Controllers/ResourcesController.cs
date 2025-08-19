using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseAutomationSystem.DataAccess;
using WarehouseAutomationSystem.Interfaces;
using WarehouseAutomationSystem.Models;

namespace WarehouseAutomationSystem.Controllers
{
    public class ResourcesController : Controller
    {
        private readonly IResourcesRepository _repository;
        private readonly WasDbContext db;

        public ResourcesController(WasDbContext context, IResourcesRepository repository)
        {
            db = context;
            _repository = repository;
        }

        public async Task<IActionResult> ResourcesList()
        {
            ViewBag.Title = "Список ресурсов";
            var resourcesList = await _repository.Get();
            return View(resourcesList);
        }

        public IActionResult AddResource()
        {
            ViewBag.Title = "Добавление ресурсов";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddResource(Resources resource)
        {
            if (ModelState.IsValid)
            {
                bool resourceExists = await db.Resources
                    .AnyAsync(r => r.Name == resource.Name);

                if (resourceExists)
                {
                    ModelState.AddModelError("Name", "Ресурс с таким именем уже существует.");
                    TempData["ErrorMessage"] = "Ресурс с таким именем уже существует.";
                    return View(resource);
                }
                await _repository.Add(resource);
                return RedirectToAction("ResourcesList");
            }
            return View(resource);
        }

        public async Task<IActionResult> EditResource()
        {
            ViewBag.Title = "Редактирование ресурсов";
            var resources = await _repository.Get();
            ViewBag.Resources = resources.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            });
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EditResource(Resources resource, int resourceNameId, string newResourceName)
        {
            if (resourceNameId == 0)
            {
                TempData["ErrorMessage"] = "Не выбран ресурс для редактирования.";
                var resources = await _repository.Get();
                ViewBag.Resources = resources.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                });
                return View();
            }
            else
            {
                if (newResourceName == null)
                {
                    TempData["ErrorMessage"] = "Новое имя не может быть пустым.";
                    var resources = await _repository.Get();
                    ViewBag.Resources = resources.Select(r => new SelectListItem
                    {
                        Value = r.Id.ToString(),
                        Text = r.Name
                    });
                    return View();
                }
                else
                {
                    await _repository.Edit(resourceNameId, newResourceName);
                    return RedirectToAction("ResourcesList");
                }
            }
        }

        public async Task<IActionResult> DeleteResource()
        {
            ViewBag.Title = "Удаление ресурсов";
            var resources = await _repository.GetToDelete();
            ViewBag.Resources = resources.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            });
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteResource(Resources resource, int resourceNameId)
        {
            if (resourceNameId == 0)
            {
                TempData["ErrorMessage"] = "Не выбран ресурс для редактирования.";
                var resources = await _repository.GetToDelete();
                ViewBag.Resources = resources.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                });
                return View();
            }
            else
            {
                _repository.Delete(resourceNameId);
                return RedirectToAction("ResourcesList");
            }
        }
    }
}