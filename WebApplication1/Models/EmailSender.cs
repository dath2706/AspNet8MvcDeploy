using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.Tasks;

public class EmailSender : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        // Logic gửi email (bạn có thể sử dụng các dịch vụ email thực tế như SMTP, SendGrid, etc.)
        // Ví dụ đơn giản (không thực hiện gửi email thực tế):
        Console.WriteLine($"Gửi email đến: {email}");
        Console.WriteLine($"Tiêu đề: {subject}");
        Console.WriteLine($"Nội dung: {htmlMessage}");
        return Task.CompletedTask;
    }
}
