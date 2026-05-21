using System.ComponentModel.DataAnnotations;

namespace IdeaBoxApp.Models;

public class IdeaBenefit
{
    public int Id { get; set; }
    

    [Display(Name = "عنوان مزیت")]
    [Required(ErrorMessage = "وارد کردن عنوان مزیت الزامی است.")]
    [MaxLength(200, ErrorMessage = "عنوان مزیت نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "توضیح مزیت")]
    [MaxLength(1000, ErrorMessage = "توضیح مزیت نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    //nav to idea
    public int IdeaId { get; set; }
    public Idea? Idea { get; set; }

    // nav to Created bu user
    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }
}
