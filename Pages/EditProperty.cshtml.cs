using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CityBreaks.Web.Pages;

public class EditPropertyModel : PageModel
{
    private readonly CityBreaksContext _context;

    public EditPropertyModel(CityBreaksContext context)
    {
        _context = context;
    }

    public Property Property { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);

        if (property == null || property.DeletedAt != null)
        {
            return NotFound();
        }

        Property = property;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);

        if (property == null)
        {
            return NotFound();
        }

        Property = property;

        if (await TryUpdateModelAsync(
            property,
            nameof(Property),
            p => p.Name,
            p => p.PricePerNight))
        {
            if (string.IsNullOrWhiteSpace(property.Name) ||
                property.Name.Length > 150)
            {
                ModelState.AddModelError("Property.Name",
                    "Informe um nome válido.");
            }

            if (property.PricePerNight <= 0)
            {
                ModelState.AddModelError("Property.PricePerNight",
                    "Informe um preço válido.");
            }

            if (ModelState.IsValid)
            {
                await _context.SaveChangesAsync();

                return RedirectToPage("/Index");
            }
        }

        return Page();
    }
}