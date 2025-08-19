using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseAutomationSystem.DataAccess;
using WarehouseAutomationSystem.Interfaces;
using WarehouseAutomationSystem.Models;

namespace WarehouseAutomationSystem.Controllers
{
    public class UnitsOfMeasureController : Controller
    {
        private readonly IUnitsOfMeasureRepository _repository;
        private readonly WasDbContext db;

        public UnitsOfMeasureController(WasDbContext context, IUnitsOfMeasureRepository repository)
        {
            db = context;
            _repository = repository;
        }

        public async Task<IActionResult> UnitsOfMeasureList()
        {
            ViewBag.Title = "Единицы измерений";
            var unitsList = await _repository.Get();
            return View(unitsList);
        }

        public IActionResult AddUnitOfMeasure()
        {
            ViewBag.Title = "Добавление единиц измерений";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddUnitOfMeasure(UnitOfMeasure unit)
        {
            if (ModelState.IsValid)
            {
                bool unitExists = await db.UnitOfMeasure
                    .AnyAsync(u => u.Name == unit.Name);

                if (unitExists)
                {
                    ModelState.AddModelError("Name", "Единица измерения с таким именем уже существует.");
                    TempData["ErrorMessage"] = "Единица измерения с таким именем уже существует.";
                    return View(unit);
                }
                await _repository.Add(unit);
                return RedirectToAction("UnitsOfMeasureList");
            }
            return View(unit);
        }

        public async Task<IActionResult> EditUnitOfMeasure()
        {
            ViewBag.Title = "Редактирование единицы измерения";
            var units = await _repository.Get();
            ViewBag.Units = units.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            });
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> EditUnitOfMeasure(UnitOfMeasure unit, int unitOfMeasureNameId, string newUnitOfMeasureName)
        {
            if (unitOfMeasureNameId == 0)
            {
                TempData["ErrorMessage"] = "Не выбрана единица измерения для редактирования.";
                var units = await _repository.Get();
                ViewBag.Units = units.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                });
                return View();
            }
            else
            {
                if (newUnitOfMeasureName == null)
                {
                    TempData["ErrorMessage"] = "Новое имя не может быть пустым.";
                    var units = await _repository.Get();
                    ViewBag.Units = units.Select(r => new SelectListItem
                    {
                        Value = r.Id.ToString(),
                        Text = r.Name
                    });
                    return View();
                }
                else
                {
                    await _repository.Edit(unitOfMeasureNameId, newUnitOfMeasureName);
                    return RedirectToAction("UnitsOfMeasureList");
                }
            }
        }

        public async Task<IActionResult> DeleteUnitOfMeasure()
        {
            ViewBag.Title = "Удаление единицы измерения";
            var units = await _repository.GetToDelete();
            ViewBag.Units = units.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            });
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUnitOfMeasure(UnitOfMeasure unit, int unitOfMeasureNameId)
        {
            if (unitOfMeasureNameId == 0)
            {
                TempData["ErrorMessage"] = "Не выбрана единица измерения для редактирования.";
                var units = await _repository.GetToDelete();
                ViewBag.Units = units.Select(r => new SelectListItem
                {
                    Value = r.Id.ToString(),
                    Text = r.Name
                });
                return View();
            }
            else
            {
                _repository.Delete(unitOfMeasureNameId);
                return RedirectToAction("UnitsOfMeasureList");
            }
        }
    }
}
