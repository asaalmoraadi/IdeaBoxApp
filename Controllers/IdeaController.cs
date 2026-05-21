using IdeaBoxApp.Data;
using IdeaBoxApp.Models;
using IdeaBoxApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdeaBoxApp.Controllers;

public class IdeaController : Controller
{
    private const int CurrentUserId = 1;
    private readonly AppDbContext _dbContext;
    private readonly IIdeaReviewService _ideaReviewService;

    public IdeaController(AppDbContext dbContext, IIdeaReviewService ideaReviewService)
    {
        _dbContext = dbContext;
        _ideaReviewService = ideaReviewService;
    }

    public async Task<IActionResult> Create(int projectId)
    {
        var projectExists = await _dbContext.Projects.AnyAsync(p => p.Id == projectId);
        if (!projectExists)
        {
            return NotFound();
        }

        return View(new Idea { ProjectId = projectId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Idea idea)
    {
        var project = await _dbContext.Projects.FindAsync(idea.ProjectId);
        if (project is null)
        {
            return NotFound();
        }

        if (project.IsFinished)
        {
            ModelState.AddModelError(string.Empty, "این پروژه پایان یافته است و امکان افزودن ایده جدید وجود ندارد.");
        }

        idea.CreatedByUserId = CurrentUserId;
        idea.CreatedAt = DateTime.UtcNow;
        idea.ApprovalStatus = IdeaApprovalStatus.Pending;
        idea.ApprovedAt = null;
        idea.RejectedAt = null;
        idea.ReviewedByUserId = null;

        ModelState.Remove(nameof(Idea.CreatedByUserId));
        ModelState.Remove(nameof(Idea.CreatedByUser));
        ModelState.Remove(nameof(Idea.Project));
        ModelState.Remove(nameof(Idea.ReviewedByUser));
        ModelState.Remove(nameof(Idea.IdeaVotes));
        ModelState.Remove(nameof(Idea.IdeaBenefits));
        ModelState.Remove(nameof(Idea.IdeaChallenges));

        if (!ModelState.IsValid)
        {
            return View(idea);
        }

        _dbContext.Ideas.Add(idea);
        await _dbContext.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = idea.Id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var idea = await _dbContext.Ideas
            .AsNoTracking()
            .Include(i => i.Project)
            .Include(i => i.CreatedByUser)
            .Include(i => i.ReviewedByUser)
            .Include(i => i.IdeaBenefits)
                .ThenInclude(b => b.CreatedByUser)
            .Include(i => i.IdeaChallenges)
                .ThenInclude(c => c.CreatedByUser)
            .Include(i => i.IdeaVotes)
                .ThenInclude(v => v.User)
            .SingleOrDefaultAsync(i => i.Id == id);

        return idea is null ? NotFound() : View(idea);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        await _ideaReviewService.ApproveIdeaAsync(id, CurrentUserId);
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        await _ideaReviewService.RejectIdeaAsync(id, CurrentUserId);
        return RedirectToAction(nameof(Details), new { id });
    }
}
