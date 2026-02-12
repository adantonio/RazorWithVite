using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using razorwithvite.Entities;

namespace razorwithvite.Pages;

public class IndexModel : PageModel
{
    private readonly DbContext dbContext;

    public IndexModel(DbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public void OnGet()
    {
        dbContext.Add(new DemoModel { Name = "Demo" });
        dbContext.SaveChanges();
    }
}
