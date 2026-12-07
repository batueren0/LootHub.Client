using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Property;
using LootHub.Client.Application.Services.Interfaces;
using LootHub.Client.Mvc.Areas.Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Areas.Management.Controllers;

[Area("Management")]
[Authorize(Roles = "Admin")]
public class PropertiesController(
    IPropertyService propertyService
    ) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(Guid? edit, CancellationToken ct)
    {
        var vm = new CatalogPageViewModel { EditId = edit };
        await FillPageAsync(vm, ct);

        if (edit is not null)
        {
            var item = vm.Items.FirstOrDefault(x => x.Id == edit);
            if (item is null)
                return RedirectToAction(nameof(Index));

            vm.Name = item.Name;
        }

        return View("Catalog", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(CatalogPageViewModel vm, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await FillPageAsync(vm, ct);
            return View("Catalog", vm);
        }

        var name = vm.Name.Trim();
        ServiceResult result = vm.EditId is null
            ? await propertyService.CreateAsync(new CreatePropertyRequest(name), ct)
            : await propertyService.UpdateAsync(vm.EditId.Value, new UpdatePropertyRequest(name), ct);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await FillPageAsync(vm, ct);
            return View("Catalog", vm);
        }

        TempData["Success"] = vm.EditId is null
            ? $"\"{name}\" eklendi."
            : $"\"{name}\" güncellendi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await propertyService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = "Özellik başarıyla silindi.";

        return RedirectToAction(nameof(Index));
    }



    private async Task FillPageAsync(CatalogPageViewModel vm, CancellationToken ct)
    {
        var properties = await propertyService.GetAllAsync(ct);
        vm.Items = properties.Data?.Select(p => new CatalogItemViewModel {
            Id = p.Id,
            Name = p.Name
        }).ToList() ?? [];

        vm.Title = "Özellikler";
        vm.ItemLabel = "Özellik";
        vm.NavKey = "properties";
        vm.ShowSlug = false;

    }
}
