namespace Cinema_project.ViewModels
{
    // =================== Register ===================
    public class RegisterViewModel
    {
        public string Email { get; set; }

        public string Password { get; set; }

        public string ConfirmPassword { get; set; }
    }

    // =================== Login ===================
    public class LoginViewModel
    {
        public string Email { get; set; }

        public string Password { get; set; }

        public bool RememberMe { get; set; }
    }

    // =================== Forgot Password ===================
    public class ForgotPasswordViewModel
    {
        public string Email { get; set; }
    }

    // =================== Reset Password ===================
    public class ResetPasswordViewModel
    {
        public string Email { get; set; }

        public string Password { get; set; }

        public string ConfirmPassword { get; set; }

        public string Token { get; set; }
    }
}
