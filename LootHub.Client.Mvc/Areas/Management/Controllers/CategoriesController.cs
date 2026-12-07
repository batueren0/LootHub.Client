using LootHub.Client.Application.Common;
using LootHub.Client.Application.DTOs.Catalog;
using LootHub.Client.Application.Services.Interfaces;
using LootHub.Client.Mvc.Areas.Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Areas.Management.Controllers;

[Area("Management")]
[Authorize(Roles = "Admin")]
public class CategoriesController(
    ICategoryService categoryService,
    IAdminCategoryService adminCategoryService) : Controller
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
            ? await adminCategoryService.CreateAsync(new CreateCategoryRequest(name), ct)
            : await adminCategoryService.UpdateAsync(vm.EditId.Value, new UpdateCategoryRequest(name), ct);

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
        var result = await adminCategoryService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = "Kategori başarıyla silindi.";

        return RedirectToAction(nameof(Index));
    }



    private async Task FillPageAsync(CatalogPageViewModel vm, CancellationToken ct)
    {
        var categories = await categoryService.GetAllAsync(ct);
        vm.Items = categories.Data?.Select(c => new CatalogItemViewModel {
            Id = c.Id,
            Name = c.Name,
            Slug = c.Slug
        }).ToList() ?? [];

        vm.Title = "Kategoriler";
        vm.ItemLabel = "Kategori";
        vm.NavKey = "categories";
        vm.ShowSlug = true;

    }

}