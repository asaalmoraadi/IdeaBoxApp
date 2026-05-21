using IdeaBoxApp.Data;
using IdeaBoxApp.Models;
using Microsoft.EntityFrameworkCore;

namespace IdeaBoxApp.Services;

public class IdeaReviewService : IIdeaReviewService
{
    private readonly AppDbContext _dbContext;

    public IdeaReviewService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task ApproveIdeaAsync(int ideaId, int reviewerUserId)
    {
        var idea = await GetIdeaAndValidateReviewerAsync(ideaId, reviewerUserId);

        idea.ApprovalStatus = IdeaApprovalStatus.Approved;
        idea.ApprovedAt = DateTime.UtcNow;
        idea.RejectedAt = null;
        idea.ReviewedByUserId = reviewerUserId;

        await _dbContext.SaveChangesAsync();
    }

    public async Task RejectIdeaAsync(int ideaId, int reviewerUserId)
    {
        var idea = await GetIdeaAndValidateReviewerAsync(ideaId, reviewerUserId);

        idea.ApprovalStatus = IdeaApprovalStatus.Rejected;
        idea.RejectedAt = DateTime.UtcNow;
        idea.ApprovedAt = null;
        idea.ReviewedByUserId = reviewerUserId;

        await _dbContext.SaveChangesAsync();
    }

    private async Task<Idea> GetIdeaAndValidateReviewerAsync(int ideaId, int reviewerUserId)
    {
        var idea = await _dbContext.Ideas.FindAsync(ideaId);
        if (idea is null)
        {
            throw new InvalidOperationException("ایده مورد نظر پیدا نشد.");
        }

        var reviewerExists = await _dbContext.Users.AnyAsync(u => u.Id == reviewerUserId);
        if (!reviewerExists)
        {
            throw new InvalidOperationException("کاربر بازبین پیدا نشد.");
        }

        return idea;
    }
}
