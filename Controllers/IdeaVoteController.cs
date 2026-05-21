using IdeaBoxApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace IdeaBoxApp.Controllers;

public class IdeaVoteController : Controller
{
    private const int CurrentUserId = 1;
    private readonly IIdeaVoteService _ideaVoteService;

    public IdeaVoteController(IIdeaVoteService ideaVoteService)
    {
        _ideaVoteService = ideaVoteService;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Vote(int ideaId, bool isAgree)
    {
        await _ideaVoteService.VoteAsync(ideaId, CurrentUserId, isAgree);
        return RedirectToAction("Details", "Idea", new { id = ideaId });
    }
}
