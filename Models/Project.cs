using System.ComponentModel.DataAnnotations;

namespace IdeaBoxApp.Models;

public class Project
{
    public int Id { get; set; }

    [Display(Name = "عنوان پروژه")]
    [Required(ErrorMessage = "وارد کردن عنوان پروژه الزامی است.")]
    [MaxLength(150, ErrorMessage = "عنوان پروژه نمی‌تواند بیشتر از ۱۵۰ کاراکتر باشد.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "توضیحات")]
    [MaxLength(1000, ErrorMessage = "توضیحات نمی‌تواند بیشتر از ۱۰۰۰ کاراکتر باشد.")]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "پایان یافته")]
    public bool IsFinished { get; set; }

    public DateTime? FinishedAt { get; set; }


    //nav to user for Created by user
    public int CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    //nav to Idea
    public ICollection<Idea> Ideas { get; set; } = new List<Idea>();
}
