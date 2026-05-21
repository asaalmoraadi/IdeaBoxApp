using IdeaBoxApp.Data;
using IdeaBoxApp.Models;
using Microsoft.EntityFrameworkCore;

namespace IdeaBoxApp.Services;

public class IdeaVoteService : IIdeaVoteService
{
    private readonly AppDbContext _dbContext;

    public IdeaVoteService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task VoteAsync(int ideaId, int userId, bool isAgree)
    {
        var ideaExists = await _dbContext.Ideas.AnyAsync(i => i.Id == ideaId);
        if (!ideaExists)
        {
            throw new InvalidOperationException("ایده مورد نظر پیدا نشد.");
        }

        var userExists = await _dbContext.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
        {
            throw new InvalidOperationException("کاربر مورد نظر پیدا نشد.");
        }

        var vote = await _dbContext.IdeaVotes
            .SingleOrDefaultAsync(v => v.IdeaId == ideaId && v.UserId == userId);

        if (vote is null)
        {
            vote = new IdeaVote
            {
                IdeaId = ideaId,
                UserId = userId,
                IsAgree = isAgree,
                CreatedAt = DateTime.UtcNow
            };

            _dbContext.IdeaVotes.Add(vote);
        }
        else
        {
            vote.IsAgree = isAgree;
            vote.UpdatedAt = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync();
    }
}
