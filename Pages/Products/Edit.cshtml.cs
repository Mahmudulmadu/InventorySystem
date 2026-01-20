using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using InventorySystem.Domain.Models;
using InventorySystem.Application.Interfaces.Services;

namespace InventorySystem.Pages.Products
{
    public class EditModel : PageModel
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ISupplierService _supplierService;

        public EditModel(
            IProductService productService,
            ICategoryService categoryService,
            ISupplierService supplierService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _supplierService = supplierService;
        }

        [BindProperty]
        public Product Product { get; set; } = new();

        public SelectList Categories { get; set; } = null!;
        public SelectList Suppliers { get; set; } = null!;

        // Load product and dropdowns
        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var product = await _productService.GetProductByIdAsync(id.Value);
            if (product == null)
                return NotFound();

            Product = product;

            await LoadDropdownsAsync();
            return Page();
        }

        // Save changes
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdownsAsync();
                return Page();
            }

            var exists = await _productService.ProductExistsAsync(Product.Id);
            if (!exists)
            {
                ModelState.AddModelError(string.Empty, "Product does not exist.");
                await LoadDropdownsAsync();
                return Page();
            }

            // Update product
            await _productService.UpdateProductAsync(Product);

            TempData["SuccessMessage"] = $"Product '{Product.Name}' updated successfully.";

            return RedirectToPage("./Index");
        }

        // Load dropdowns for categories and suppliers
        private async Task LoadDropdownsAsync()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var suppliers = await _supplierService.GetAllSuppliersAsync();

            Categories = new SelectList(categories, "Id", "Name", Product.CategoryId);
            Suppliers = new SelectList(suppliers, "Id", "Name", Product.SupplierId);
        }
    }
}
