using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace PSA.Pages;

public class PersonCreatedModel: PageModel
{
    private readonly ILogger<IndexModel> _logger;

    public PersonCreatedModel(ILogger<IndexModel> logger, AppDbContext db)
    {
        _logger = logger;
    }

    public void OnGet()
    {

    }
}
