namespace AuthSystem.Models
{
    public class UserAdminRegisterDto
    {
        public string Username { get; set; }  // اسم المستخدم
        public string Email { get; set; }     // البريد الالكتروني
        public string Password { get; set; }  // كلمة المرور
        public string Role { get; set; } = "Admin"; // افتراضي Admin
    }
}
