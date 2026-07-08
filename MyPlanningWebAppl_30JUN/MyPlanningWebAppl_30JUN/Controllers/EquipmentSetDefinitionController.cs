using Microsoft.AspNetCore.Mvc;
using MyPlanningWebAppl_30JUN.Data;
using MyPlanningWebAppl_30JUN.Models;

namespace MyPlanningWebAppl_30JUN.Controllers;

public class EquipmentSetDefinitionController : Controller
{
    private const int PageSize = 10;
    private readonly IEquipmentSetRepository _repository;

    public EquipmentSetDefinitionController(IEquipmentSetRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? plant,
        string? equipmentSet,
        string? departmentClass,
        string? resource,
        string? headEquipment,
        string? moldEquipment,
        string? equipmentStatus,
        int pageNumber = 1,
        bool load = false,
        CancellationToken cancellationToken = default)
    {
        var criteria = new EquipmentSetSearchCriteria
        {
            Plant = plant,
            EquipmentSet = equipmentSet,
            DepartmentClass = departmentClass,
            Resource = resource,
            HeadEquipment = headEquipment,
            MoldEquipment = moldEquipment,
            EquipmentStatus = equipmentStatus
        };

        var model = new EquipmentSetDefinitionPageViewModel
        {
            Search = criteria,
            IsLoaded = load,
            PageNumber = pageNumber <= 0 ? 1 : pageNumber,
            PageSize = PageSize,
            PlantLov = await _repository.GetPlantLovAsync(cancellationToken),
            DepartmentClassLov = await _repository.GetDepartmentClassLovAsync(criteria.Plant, cancellationToken),
            ResourceLov = await _repository.GetResourceLovAsync(cancellationToken),
            EquipmentSetLov = await _repository.GetEquipmentSetLovAsync(cancellationToken),
            HeadEquipmentLov = await _repository.GetHeadEquipmentLovAsync(cancellationToken),
            MoldEquipmentLov = await _repository.GetMoldEquipmentLovAsync(cancellationToken),
            EquipmentStatusLov = new[] { "ON", "OFF" }
        };

        if (load)
        {
            var result = await _repository.SearchAsync(criteria, model.PageNumber, PageSize, cancellationToken);
            model.Rows = result.Rows;
            model.TotalCount = result.TotalCount;
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> DepartmentClassLov(string? plant, CancellationToken cancellationToken = default)
    {
        var values = await _repository.GetDepartmentClassLovAsync(plant, cancellationToken);
        return Json(values);
    }

    [HttpGet]
    public async Task<IActionResult> Create(bool modal = false, CancellationToken cancellationToken = default)
    {
        ViewData["IsModal"] = modal;
        await LoadEquipmentMasterLovAsync(cancellationToken);
        return View(new EquipmentMasterInputModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EquipmentMasterInputModel model, string actionType, bool modal = false, CancellationToken cancellationToken = default)
    {
        if (string.Equals(actionType, "Cancel", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction(nameof(Index));
        }

        if (string.Equals(actionType, "Clear", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.Clear();
            ViewData["IsModal"] = modal;
            await LoadEquipmentMasterLovAsync(cancellationToken);
            return View(new EquipmentMasterInputModel());
        }

        if (!ModelState.IsValid)
        {
            ViewData["IsModal"] = modal;
            await LoadEquipmentMasterLovAsync(cancellationToken);
            return View(model);
        }

        await _repository.CreateAsync(model, cancellationToken);
        TempData["StatusMessage"] = "Equipment Master entry saved successfully.";
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadEquipmentMasterLovAsync(CancellationToken cancellationToken)
    {
        ViewBag.EquipmentSetLov = await _repository.GetEquipmentSetLovAsync(cancellationToken);
        ViewBag.HeadEquipmentLov = await _repository.GetHeadEquipmentLovAsync(cancellationToken);
        ViewBag.MoldEquipmentLov = await _repository.GetMoldEquipmentLovAsync(cancellationToken);
        ViewBag.EquipmentStatusLov = new[] { "ON", "OFF" };
    }

    [HttpGet]
    public async Task<IActionResult> Edit(long id, bool modal = false, CancellationToken cancellationToken = default)
    {
        var model = await _repository.GetByIdAsync(id, cancellationToken);
        if (model is null)
        {
            return NotFound();
        }

        ViewData["IsModal"] = modal;
        await LoadEquipmentMasterLovAsync(cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EquipmentMasterInputModel model, string actionType, bool modal = false, CancellationToken cancellationToken = default)
    {
        if (string.Equals(actionType, "Cancel", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction(nameof(Index));
        }

        if (string.Equals(actionType, "Clear", StringComparison.OrdinalIgnoreCase))
        {
            if (model.Id.HasValue)
            {
                return RedirectToAction(nameof(Edit), new { id = model.Id.Value, modal });
            }

            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            ViewData["IsModal"] = modal;
            await LoadEquipmentMasterLovAsync(cancellationToken);
            return View(model);
        }

        var updated = await _repository.UpdateAsync(model, cancellationToken);
        if (!updated)
        {
            ModelState.AddModelError(string.Empty, "Unable to update the record.");
            ViewData["IsModal"] = modal;
            await LoadEquipmentMasterLovAsync(cancellationToken);
            return View(model);
        }

        TempData["StatusMessage"] = "Equipment Master entry updated successfully.";
        return RedirectToAction(nameof(Index));
    }
}
