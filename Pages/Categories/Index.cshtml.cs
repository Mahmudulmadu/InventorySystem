using Microsoft.AspNetCore.Mvc.RazorPages;
using InventorySystem.Domain.Models;
using InventorySystem.Application.Interfaces.Services;

namespace InventorySystem.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ICategoryService _categoryService;

        public IndexModel(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public List<Category> Categories { get; set; } = new();

        public async Task OnGetAsync()
        {
            Categories = (await _categoryService.GetAllCategoriesAsync()).ToList();
        }
    }
}
