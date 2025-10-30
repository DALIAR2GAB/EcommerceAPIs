using EcommerceApi.DTO;
using EcommerceApi.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Server.IIS;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
using System.Net;

namespace EcommerceApi.Repositorys.Register
{
    public class Reporegister : IReporegister
    {
        public readonly AppDbContext _context;

        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;//email

        public Reporegister(AppDbContext appDbContext, IWebHostEnvironment env, IConfiguration configuration)
        {
            _context = appDbContext;
            _env = env;
            _config = configuration;
        }

        public async Task<bool> ActivateUserAsync(string code)
        {
            var user = await _context.Members.FirstOrDefaultAsync(u => u.EmailCode == code);
            if (user == null)
                return false;

            user.IsActive = true;
            user.EmailCode = null;

            await _context.SaveChangesAsync();
            return true;
        }


        public async Task Register(registerdto dto)
        {
            string? imagePath = null;

            if (dto.ProfileImage != null)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.ProfileImage.FileName);
                var webRootPath = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                var savePath = Path.Combine(webRootPath, "images", fileName);

                Directory.CreateDirectory(Path.GetDirectoryName(savePath)!);

                using var stream = new FileStream(savePath, FileMode.Create);
                await dto.ProfileImage.CopyToAsync(stream);

                imagePath = "/images/" + fileName;
            }

            // إنشاء كود التفعيل
            var emailCode = Guid.NewGuid().ToString().Substring(0, 6);

            Member add = new Member
            {
                Email = dto.Email,
                FullName = dto.FullName,
                Gender = dto.Gender,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                ProfileImage = imagePath,
                EmailCode = emailCode,
                IsActive = false
            };

            _context.Members.Add(add);
            await _context.SaveChangesAsync();

            // إرسال الإيميل بعد الحفظ
            var subject = "كود تفعيل الحساب";
            var body = $"كود تفعيل حسابك هو: {emailCode}";
            await SendEmailAsync(dto.Email, subject, body);


        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(
                    _config["EmailSettings:Email"],
                    _config["EmailSettings:Password"]),
                EnableSsl = true,
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_config["EmailSettings:Email"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = false,
            };
            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
        }

        public async Task<List<getregisterdto>> getallmembers()
        {
            var res = await _context.Members.Select(m => new getregisterdto
            {
                FullName = m.FullName,
                Email = m.Email
            }).ToListAsync();
            return res;
        }
    }
}
