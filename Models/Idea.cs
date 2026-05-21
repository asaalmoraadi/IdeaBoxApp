using System.ComponentModel.DataAnnotations;

namespace IdeaBoxApp.Models;

public class Idea
{
    public int Id { get; set; }

    [Display(Name = "عنوان ایده")]
    [Required(ErrorMessage = "وارد کردن عنوان ایده الزامی است.")]
    [MaxLength(150, ErrorMessage = "عنوان ایده نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "توضیحات ایده")]
    [MaxLength(2000, ErrorMessage = "توضیحات ایده نمی‌تواند بیشتر از ۲۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    [Display(Name = "وضعیت تایید")]
    public IdeaApprovalStatus ApprovalStatus { get; set; } = IdeaApprovalStatus.Pending;

    public DateTime? ApprovedAt { get; set; }
    public DateTime? RejectedAt { get; set; }


    
    //nav to user for Created by user
    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

   //nav to user for Reviewd by user
    public int? ReviewedByUserId { get; set; }
    public User? ReviewedByUser { get; set; }
    
    
    

    //nav to Project
    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    //nav to User

    //nav to Benefit
    public ICollection<IdeaBenefit> IdeaBenefits { get; set; } = new List<IdeaBenefit>();

    //nav to challenge
    public ICollection<IdeaChallenge> IdeaChallenges { get; set; } = new List<IdeaChallenge>();

    //Vote
    public ICollection<IdeaVote> IdeaVotes { get; set; } = new List<IdeaVote>();


}
