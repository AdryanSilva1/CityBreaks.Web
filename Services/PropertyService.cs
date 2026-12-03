using CityBreaks.Web.Data;

namespace CityBreaks.Web.Services;

public class PropertyService
{
    private readonly CityBreaksContext _context;

    public PropertyService(CityBreaksContext context)
    {
        _context = context;
    }

    public async Task DeleteAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);

        if (property != null && property.DeletedAt == null)
        {
            property.DeletedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}