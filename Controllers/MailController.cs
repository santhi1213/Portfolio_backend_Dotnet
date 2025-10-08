using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MailController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public MailController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // POST: api/mail
        [HttpPost]
        public IActionResult SendMail([FromBody] ContactForm form)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // SMTP configuration from appsettings.json
                var smtpHost = _configuration["SMTP:Host"];
                var smtpPort = int.Parse(_configuration["SMTP:Port"]);
                var smtpUser = _configuration["SMTP:User"];
                var smtpPass = _configuration["SMTP:Pass"];

                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUser, smtpPass),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(smtpUser),
                    Subject = form.Subject,
                    Body = $"Name: {form.Name}\nEmail: {form.Email}\nMessage:\n{form.Message}",
                    IsBodyHtml = false
                };

                mailMessage.To.Add("santhiraju32@gmail.com"); // your receiving email

                client.Send(mailMessage);

                return Ok(new { message = "Email sent successfully!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }

    // DTO for contact form
    public class ContactForm
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
