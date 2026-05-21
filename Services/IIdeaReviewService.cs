namespace IdeaBoxApp.Services;

public interface IIdeaReviewService
{
    Task ApproveIdeaAsync(int ideaId, int reviewerUserId);
    Task RejectIdeaAsync(int ideaId, int reviewerUserId);
}
