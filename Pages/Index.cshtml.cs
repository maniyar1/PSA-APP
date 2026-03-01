using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace PSA.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private AppDbContext _db; 

    [BindProperty]
    public PersonBindingModel Input {get; set;}

    public IndexModel(ILogger<IndexModel> logger, AppDbContext db)
    {
        _logger = logger;
	_db = db;
    }

    public void OnGet()
    {

    }

    public IActionResult OnPost(PersonBindingModel input)
    {
	    if (!ModelState.IsValid) {
		    return Page();
	    }
	    var person = new Person {
		    Name = input.Name
	    };
	    _db.Add(person);
	    _db.SaveChanges();
	    return RedirectToPage("PersonCreated");
    }
}
