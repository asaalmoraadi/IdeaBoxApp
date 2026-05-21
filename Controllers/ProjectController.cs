using IdeaBoxApp.Data;
using IdeaBoxApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdeaBoxApp.Controllers;

public class ProjectController : Controller
{
    private const int CurrentUserId = 1;
    private readonly AppDbContext _dbContext;

    public ProjectController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IActionResult> Index()
    {
        var projects = await _dbContext.Projects
            .AsNoTracking()
            .Include(p => p.CreatedByUser)
            .Select(p => new
            {
                p.Id,
                p.Title,
                p.Description,
                p.CreatedAt,
                p.IsFinished,
                p.FinishedAt,
                CreatedByUserName = p.CreatedByUser == null
                    ? string.Empty
                    : p.CreatedByUser.FirstName + " " + p.CreatedByUser.LastName,
                IdeaCount = p.Ideas.Count
            })
            .ToListAsync();

        return View(projects);
    }

    public async Task<IActionResult> Details(int id)
    {
        var project = await _dbContext.Projects
            .AsNoTracking()
            .Include(p => p.CreatedByUser)
            .Include(p => p.Ideas)
                .ThenInclude(i => i.CreatedByUser)
            .SingleOrDefaultAsync(p => p.Id == id);

        return project is null ? NotFound() : View(project);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Project project)
    {
        project.CreatedByUserId = CurrentUserId;
        project.CreatedAt = DateTime.UtcNow;
        project.IsFinished = false;
        project.FinishedAt = null;

        ModelState.Remove(nameof(Project.CreatedByUserId));
        ModelState.Remove(nameof(Project.CreatedByUser));
        ModelState.Remove(nameof(Project.Ideas));

        if (!ModelState.IsValid)
        {
            return View(project);
        }

        _dbContext.Projects.Add(project);
        await _dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = project.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> FinishProject(int id)
    {
        var project = await _dbContext.Projects.FindAsync(id);
        if (project is null)
        {
            return NotFound();
        }

        project.IsFinished = true;
        project.FinishedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id });
    }
}
