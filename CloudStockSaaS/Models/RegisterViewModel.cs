using System.ComponentModel.DataAnnotations;

namespace CloudStockSaaS.Models
{
    public class RegisterViewModel
    {
        // بيانات المتجر
        [Required(ErrorMessage = "اسم المتجر مطلوب")]
        [Display(Name = "اسم المتجر")]
        public string OrganizationName { get; set; } = "";

        [Required(ErrorMessage = "النطاق المختصر مطلوب")]
        [Display(Name = "النطاق المختصر (بالإنجليزية بدون مسافات)")]
        public string Subdomain { get; set; } = "";

        // بيانات المدير
        [Required(ErrorMessage = "اسم المدير مطلوب")]
        [Display(Name = "اسمك الكامل")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [Display(Name = "البريد الإلكتروني")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور")]
        public string Password { get; set; } = "";
    }
}