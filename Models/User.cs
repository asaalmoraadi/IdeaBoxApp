using System.ComponentModel.DataAnnotations;

namespace IdeaBoxApp.Models;

public class User
{
    public int Id { get; set; }

    [Display(Name = "نام")]
    [Required(ErrorMessage = "وارد کردن نام الزامی است.")]
    [MaxLength(100, ErrorMessage = "نام نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "نام خانوادگی")]
    [Required(ErrorMessage = "وارد کردن نام خانوادگی الزامی است.")]
    [MaxLength(100, ErrorMessage = "نام خانوادگی نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "شماره تلفن")]
    [Required(ErrorMessage = "وارد کردن شماره تلفن الزامی است.")]
    [MaxLength(20, ErrorMessage = "شماره تلفن نمی‌تواند بیشتر از ۲۰ کاراکتر باشد.")]
    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Project> CreatedProjects { get; set; } = new List<Project>();
    public ICollection<Idea> CreatedIdeas { get; set; } = new List<Idea>();
    public ICollection<IdeaVote> IdeaVotes { get; set; } = new List<IdeaVote>();
    public ICollection<IdeaBenefit> CreatedIdeaBenefits { get; set; } = new List<IdeaBenefit>();
    public ICollection<IdeaChallenge> CreatedIdeaChallenges { get; set; } = new List<IdeaChallenge>();
    public ICollection<Idea> ReviewedIdeas { get; set; } = new List<Idea>();
}
