using Microsoft.Extensions.Configuration;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Infrastructure.Email
{
    public class EmailService(IConfiguration _configuration) : IEmailService
    {
        public async Task SendEmail(string To, string subject, string msg)
        {
            var emailSettings = new EmailOptions
            {
                SmtpHost = _configuration["EmailSettings:SmtpHost"],
                SmtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]!),
                SmtpUseSSL = bool.Parse(_configuration["EmailSettings:SmtpUseSSL"]!),
                SmtpUser = _configuration["EmailSettings:SmtpUser"]!,
                SmtpPassword = _configuration["EmailSettings:SmtpPassword"],
                FromName = _configuration["EmailSettings:FromName"]!
            };
            string fromMail = emailSettings.SmtpUser;
            string fromPassword = emailSettings.SmtpPassword;

            MailMessage message = new MailMessage();
            message.From = new MailAddress(fromMail);
            message.Subject = subject;
            message.To.Add(new MailAddress(To));
            message.Body = msg;
            message.IsBodyHtml = true;

            var smtpClient = new SmtpClient(emailSettings.SmtpHost)
            {
                Port = emailSettings.SmtpPort,
                Credentials = new NetworkCredential(fromMail, fromPassword),
                EnableSsl = emailSettings.SmtpUseSSL,
            };

            await smtpClient.SendMailAsync(message);

        }
    }
}
