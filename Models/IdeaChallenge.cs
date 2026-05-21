using System.ComponentModel.DataAnnotations;

namespace IdeaBoxApp.Models;

public class IdeaChallenge
{
    public int Id { get; set; }

    [Display(Name = "عنوان چالش")]
    [Required(ErrorMessage = "وارد کردن عنوان چالش الزامی است.")]
    [MaxLength(200, ErrorMessage = "عنوان چالش نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "توضیح چالش")]
    [MaxLength(1000, ErrorMessage = "توضیح چالش نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    //nav to idea
    public int IdeaId { get; set; }
    public Idea? Idea { get; set; }

    //nav to created by user
    public User? CreatedByUser { get; set; }
     public int CreatedByUserId { get; set; }
}
