using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;

namespace CustomerWebSite.ViewModels
{
  public class ContactViewModel : IValidatableObject
  {
    [Required(ErrorMessage = "姓名未填寫")]
    [Display(Name = "姓名")]
    [StringLength(maximumLength: 8, MinimumLength = 3, ErrorMessage = "最少3字")]
    public string Name { get; set; }

    [EmailAddress(ErrorMessage = "email格式錯誤")]
    [Display(Name = "電子郵件")]
    public string? Email { get; set; }
    [Display(Name = "聯絡地化")]
    public string? Phone { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
      if (string.IsNullOrEmpty(Email) && string.IsNullOrEmpty(Phone))
      {
        yield return new ValidationResult("Email與電話必須至少填寫一項!");
      }
    }
  }
}