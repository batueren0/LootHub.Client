using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Brand;
using LootHub.Client.Application.Services.Interfaces;
using LootHub.Client.Mvc.Areas.Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Areas.Management.Controllers;

[Area("Management")]
[Authorize(Roles = "Admin")]
public class BrandsController(
    IBrandService brandService,
    IAdminBrandService adminBrandService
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
            ? await adminBrandService.CreateAsync(new CreateBrandRequest(name), ct)
            : await adminBrandService.UpdateAsync(vm.EditId.Value, new UpdateBrandRequest(name), ct);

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
        var result = await adminBrandService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = "Marka başarıyla silindi.";

        return RedirectToAction(nameof(Index));
    }



    private async Task FillPageAsync(CatalogPageViewModel vm, CancellationToken ct)
    {
        var brands = await brandService.GetAllAsync(ct);
        vm.Items = brands.Data?.Select(b => new CatalogItemViewModel {
            Id = b.Id,
            Name = b.Name,
            Slug = b.Slug
        }).ToList() ?? [];

        vm.Title = "Markalar";
        vm.ItemLabel = "Marka";
        vm.NavKey = "brands";
        vm.ShowSlug = true;

    }
}
