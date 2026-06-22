namespace SharedDTO.DataTransferObjects
{
    // 1. المرحلة الأولى: المستخدم بيدخل إيميله عشان يبعت الكود
    public record ForgotPasswordDto(string Email);

    // 2. المرحلة الثانية: المستخدم بيدخل الكود اللي جاله على الإيميل للتأكد
    public record VerifyCodeDto(string Email, string Code);

    // 3. المرحلة الثالثة: إرسال الباسورد الجديد مع الكود للتغيير الفعلي
    public record ResetPasswordDto(
        string Email,
        string Code,
        string NewPassword,
        string ConfirmPassword
    );
}