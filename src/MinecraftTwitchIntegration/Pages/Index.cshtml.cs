using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MinecraftTwitchIntegration.Commanders;
using MinecraftTwitchIntegration.Data;

namespace MinecraftTwitchIntegration.Pages;

public class IndexModel : PageModel
{
    private ILogger<IndexModel> _logger;
    private DataContext _dataContext;
    private IMinecraftServerCommander _minecraftServerCommander;

    [BindProperty]
    public bool IsOpen { get; set; }

    [BindProperty]
    public string Command { get; set; } = string.Empty;

    public IndexModel(
        IMinecraftServerCommander minecraftServerCommander,
        DataContext dataContext,
        ILogger<IndexModel> logger)
    {
        _minecraftServerCommander = minecraftServerCommander;
        _dataContext = dataContext;
        _logger = logger;
    }

    public async Task OnGet()
    {
        var x = await _dataContext.VaultSessions.OrderByDescending(v => v.Id).FirstOrDefaultAsync();
        if (x == null || !x.IsOpen)
        {
            IsOpen = false;
        }
        else
        {
            IsOpen = true;
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var x = await _dataContext.VaultSessions.FirstOrDefaultAsync(v => v.IsOpen);
        if (x == null)
        {
            await _dataContext.VaultSessions.AddAsync(new VaultSession{IsOpen = true});
            await _dataContext.SaveChangesAsync();
            return RedirectToPage("Index");
        }

        x.IsOpen = IsOpen;
        await _dataContext.SaveChangesAsync();

        return RedirectToPage("Index");
    }

    public async Task<IActionResult> OnPostCommandAsync()
    {
        await _minecraftServerCommander.SendCommandAsync(Command);

        return RedirectToPage("Index");
    }


    public async Task<IActionResult> OnPostStopServerAsync()
    {
        //await _minecraftServerCommander.SendCommandAsync("backup");
        await _minecraftServerCommander.SendCommandAsync("stop");

        return RedirectToPage("Index");
    }
}
