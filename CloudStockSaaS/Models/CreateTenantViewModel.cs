
using System.ComponentModel.DataAnnotations;

namespace CloudStockSaaS.Models
{
    public class CreateTenantViewModel
    {
        [Required(ErrorMessage = "اسم المؤسسة مطلوب")]
        [Display(Name = "اسم المؤسسة (المتجر)")]
        public string OrganizationName { get; set; } = "";

        [Required(ErrorMessage = "النطاق المختصر مطلوب")]
        [Display(Name = "النطاق المختصر (بالإنجليزية)")]
        public string Subdomain { get; set; } = "";

        // بيانات مدير المتجر
        [Required(ErrorMessage = "اسم المدير مطلوب")]
        [Display(Name = "اسم مدير المتجر")]
        public string AdminFullName { get; set; } = "";

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب")]
        [EmailAddress(ErrorMessage = "صيغة البريد غير صحيحة")]
        [Display(Name = "البريد الإلكتروني للمدير")]
        public string AdminEmail { get; set; } = "";

        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [DataType(DataType.Password)]
        [Display(Name = "كلمة المرور")]
        public string AdminPassword { get; set; } = "";
    }
}