using CityBreaks.Web.Data;
using CityBreaks.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CityBreaks.Web.Pages;

public class CreatePropertyModel : PageModel
{
    private readonly CityBreaksContext _context;

    public CreatePropertyModel(CityBreaksContext context)
    {
        _context = context;
    }

    [BindProperty]
    public string Name { get; set; } = "";

    [BindProperty]
    public decimal PricePerNight { get; set; }

    [BindProperty]
    public int CityId { get; set; }

    public SelectList Cities { get; set; } = null!;

    public async Task OnGetAsync()
    {
        Cities = new SelectList(
            await _context.Cities.ToListAsync(), "Id", "Name");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || Name.Length > 150)
        {
            ModelState.AddModelError("Name", "Informe um nome válido.");
        }

        if (PricePerNight <= 0)
        {
            ModelState.AddModelError("PricePerNight", "Informe um preço válido.");
        }

        if (!await _context.Cities.AnyAsync(c => c.Id == CityId))
        {
            ModelState.AddModelError("CityId", "Selecione uma cidade válida.");
        }

        if (!ModelState.IsValid)
        {
            await OnGetAsync();
            return Page();
        }

        Property property = new Property
        {
            Name = Name,
            PricePerNight = PricePerNight,
            CityId = CityId
        };

        await _context.Properties.AddAsync(property);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}