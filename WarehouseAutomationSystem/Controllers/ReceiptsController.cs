using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WarehouseAutomationSystem.DataAccess;
using WarehouseAutomationSystem.Interfaces;
using WarehouseAutomationSystem.Models;

namespace WarehouseAutomationSystem.Controllers
{
    public class ReceiptsController : Controller
    {
        private readonly IResourcesRepository _repositoryR;
        private readonly IUnitsOfMeasureRepository _repositoryU;
        private readonly IReceiptsRepository _repositoryReceipts;
        private readonly WasDbContext db;

        public ReceiptsController(WasDbContext context, IResourcesRepository resourcesRepository, IUnitsOfMeasureRepository unitsRepository, IReceiptsRepository receiptsRepository)
        {
            db = context;
            _repositoryR = resourcesRepository;
            _repositoryU = unitsRepository;
            _repositoryReceipts = receiptsRepository;
        }

        public async Task<IActionResult> ReceiptsList()
        {
            ViewBag.Title = "Список поступлений";
            var receipts = await _repositoryReceipts.Get();
            var documentNumber = await db.ReceiptDocument.ToListAsync();
            ViewBag.DocumentsNubmer = documentNumber.Select(d => new SelectListItem
            {
                Value = d.id.ToString(),
                Text = d.receiptNumber
            }).ToList();
            var resources = await _repositoryR.Get();
            ViewBag.Resources = resources.Select(r => new SelectListItem
            {
                Value = r.Id.ToString(),
                Text = r.Name
            }).ToList();
            var units = await _repositoryU.Get();
            ViewBag.UnitsOfMeasure = units.Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text = u.Name
            }).ToList();
            return View(receipts);
        }

        public async Task<IActionResult> AddReceipt()
        {
            ViewBag.Title = "Регистрация поступлений";
            var resources = await _repositoryR.Get();
            ViewBag.Resources = resources.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            }).ToList();
            var units = await _repositoryU.Get();
            ViewBag.UnitsOfMeasure = units.Select(d => new SelectListItem
            {
                Value = d.Id.ToString(),
                Text = d.Name
            }).ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddReceipt(Receipts receipt, string receiptNumber, DateTime date)
        {
            using (var transaction = await db.Database.BeginTransactionAsync())
            {
                bool receiptNumberExists = await db.ReceiptDocument
                        .AnyAsync(r => r.receiptNumber == receiptNumber);

                if (receiptNumberExists)
                {
                    TempData["ErrorMessage"] = "Такой номер документа уже существует.";
                    var resources = await _repositoryR.Get();
                    ViewBag.Resources = resources.Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = d.Name
                    }).ToList();
                    var units = await _repositoryU.Get();
                    ViewBag.UnitsOfMeasure = units.Select(d => new SelectListItem
                    {
                        Value = d.Id.ToString(),
                        Text = d.Name
                    }).ToList();
                    return View(receipt);
                }
                else
                {
                    var receiptDocument = new ReceiptDocument
                    {
                        receiptNumber = receiptNumber,
                        date = date.ToUniversalTime()
                    };
                    var existingResource = await db.Resources
                        .FirstOrDefaultAsync(r => r.Id == receipt.ResourceId);
                    var existingUnit = await db.UnitOfMeasure
                        .FirstOrDefaultAsync(u => u.Id == receipt.UnitOfMeasureId);
                    existingResource.IsActive = true;
                    existingUnit.IsActive = true;

                    db.ReceiptDocument.Add(receiptDocument);
                    await db.SaveChangesAsync();

                    receipt.ReceiptDocumentId = await db.ReceiptDocument
                        .Where(r => r.receiptNumber == receiptNumber)
                        .Select(r => r.id)
                        .FirstOrDefaultAsync();

                    if (ModelState.IsValid)
                    {
                        await db.AddAsync(receipt);
                        await db.SaveChangesAsync();
                        await transaction.CommitAsync();
                        return RedirectToAction("ReceiptsList");
                    }
                    else
                    {
                        await transaction.RollbackAsync();
                        TempData["ErrorMessage"] = "Произошла ошибка при добавлении документа. Проверьте правильность ввода данных.";
                        var resources = await _repositoryR.Get();
                        ViewBag.Resources = resources.Select(d => new SelectListItem
                        {
                            Value = d.Id.ToString(),
                            Text = d.Name
                        }).ToList();
                        var units = await _repositoryU.Get();
                        ViewBag.UnitsOfMeasure = units.Select(d => new SelectListItem
                        {
                            Value = d.Id.ToString(),
                            Text = d.Name
                        }).ToList();
                        return View(receipt);
                    }
                }
            }
        }

        public async Task<IActionResult> DeleteReceipt()
        {
            ViewBag.Title = "Удаление поступления";
            var resources = await _repositoryReceipts.Get();
            ViewBag.Receipts = resources.Select(r => new SelectListItem
            {
                Value = r.id.ToString(),
                Text = r.ReceiptDocument?.receiptNumber
            });
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteReceipt(Receipts receipt, int receiptNumberId)
        {
            if (receiptNumberId == 0)
            {
                TempData["ErrorMessage"] = "Не выбрано поступление для удаления.";
                var resources = await _repositoryReceipts.Get();
                ViewBag.Receipts = resources.Select(r => new SelectListItem
                {
                    Value = r.id.ToString(),
                    Text = r.ReceiptDocument?.receiptNumber
                });
                return View();
            }
            else
            {
                await _repositoryReceipts.Delete(receiptNumberId);
                return RedirectToAction("ReceiptsList");
            }
        }
    }
}
