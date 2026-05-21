namespace IdeaBoxApp.Services;

public interface IIdeaVoteService
{
    Task VoteAsync(int ideaId, int userId, bool isAgree);
}
