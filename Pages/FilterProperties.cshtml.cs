using CityBreaks.Web.Models;
using CityBreaks.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages;

public class FilterPropertiesModel : PageModel
{
    private readonly PropertyService _propertyService;

    public FilterPropertiesModel(PropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [BindProperty(SupportsGet = true)]
    public decimal? MinPrice { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? MaxPrice { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? CityName { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? PropertyName { get; set; }

    public List<Property> Properties { get; set; } = new List<Property>();

    public async Task OnGetAsync()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        if (MinPrice.HasValue && MaxPrice.HasValue &&
            MinPrice.Value > MaxPrice.Value)
        {
            ModelState.AddModelError("",
                "O preço mínimo não pode ser maior que o máximo.");

            return;
        }

        Properties = await _propertyService.GetFilteredAsync(
            MinPrice,
            MaxPrice,
            CityName,
            PropertyName);
    }
}