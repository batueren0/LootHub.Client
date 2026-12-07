using LootHub.Client.Application.DTOs.Catalog;
using LootHub.Client.Application.Services.Interfaces;
using LootHub.Client.Mvc.Areas.Management.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LootHub.Client.Mvc.Areas.Management.Controllers;

[Area("Management")]
[Authorize(Roles = "Admin")]
public class ProductsController(
    IProductService productService,
    IAdminProductService adminProductService,
    ICategoryService categoryService,
    IBrandService brandService,
    IPropertyService propertyService) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] ProductQuery query, CancellationToken ct)
    {
        query.PageSize = 20;
        var products = await productService.GetPagedAsync(query, ct);
        var categories = await categoryService.GetAllAsync(ct);
        if (!products.IsSuccess)
            TempData["Error"] = products.ErrorMessage;

        var model = new AdminProductsViewModel
        {
            Query = query,
            Products = products.Data ?? new(),
            Categories = categories.Data ?? [],
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(CancellationToken ct)
    {
        var vm = new ProductFormViewModel();
        await FillListsAsync(vm, ct);

        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductFormViewModel vm, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            await FillListsAsync(vm, ct);
            return View("Form", vm);
        }

        var result = await adminProductService.CreateAsync(ToCreateRequest(vm), ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await FillListsAsync(vm, ct);
            return View("Form", vm);
        }

        TempData["Success"] = $"\"{result.Data!.Name}\" oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string slug, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return NotFound();

        var response = await productService.GetBySlugAsync(slug, ct);
        if (response.StatusCode == 404)
            return NotFound();
        if (!response.IsSuccess)
        {
            TempData["Error"] = response.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var product = response.Data!;
        var vm = new ProductFormViewModel
        {
            Id = product.Id,
            Slug = product.Slug,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            BrandId = product.BrandId,
            CategoryId = product.CategoryId,
            Properties = product.Properties.Select(p => new PropertyRowViewModel
            {
                PropertyId = p.PropertyId,
                Value = p.Value,
            }).ToList()
        };

        await FillListsAsync(vm, ct);
        return View("Form", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductFormViewModel vm, CancellationToken ct)
    {
        if (vm.Id is null)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await FillListsAsync(vm, ct);
            return View("Form", vm);
        }

        var result = await adminProductService.UpdateAsync(vm.Id.Value, ToUpdateRequest(vm), ct);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await FillListsAsync(vm, ct);
            return View("Form", vm);
        }

        TempData["Success"] = $"\"{vm.Name}\" güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var result = await adminProductService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = "Ürün silindi.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Stock(Guid id, StockAction stockAction, int quantity, string? returnUrl, CancellationToken ct)
    {
        var result = await adminProductService.UpdateStockAsync(id, new UpdateStockRequest(stockAction, quantity), ct);
        if (!result.IsSuccess)
            TempData["Error"] = result.ErrorMessage;
        else
            TempData["Success"] = "Stok güncellendi.";

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction(nameof(Index));
    }

    private async Task FillListsAsync(ProductFormViewModel vm, CancellationToken ct)
    {
        var brands = await brandService.GetAllAsync(ct);
        var categories = await categoryService.GetAllAsync(ct);
        var properties = await propertyService.GetAllAsync(ct);

        vm.Brands = brands.Data ?? [];
        vm.Categories = categories.Data ?? [];
        vm.AllProperties = properties.Data ?? [];
    }

    private static List<ProductPropertyRequest> ToPropertyRequests(ProductFormViewModel vm) =>
        vm.Properties
            .Where(p => p.PropertyId.HasValue && !string.IsNullOrWhiteSpace(p.Value))
            .Select(p => new ProductPropertyRequest(p.PropertyId!.Value, p.Value!.Trim()))
            .ToList();

    private static CreateProductRequest ToCreateRequest(ProductFormViewModel vm) => new(
        vm.Name.Trim(),
        vm.Description.Trim(),
        vm.Price,
        vm.Stock,
        string.IsNullOrWhiteSpace(vm.ImageUrl) ? null : vm.ImageUrl.Trim(),
        vm.BrandId!.Value,
        vm.CategoryId!.Value,
        ToPropertyRequests(vm));

    private static UpdateProductRequest ToUpdateRequest(ProductFormViewModel vm) => new(
        vm.Name.Trim(),
        vm.Description.Trim(),
        vm.Price,
        vm.Stock,
        string.IsNullOrWhiteSpace(vm.ImageUrl) ? null : vm.ImageUrl.Trim(),
        vm.BrandId!.Value,
        vm.CategoryId!.Value,
        ToPropertyRequests(vm));
}
