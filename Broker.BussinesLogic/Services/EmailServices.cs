using Broker.Models.Common;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.IO;
using System.Threading.Tasks;


namespace Broker.BusinessLogic.Services
{
    public class EmailServices
    {
        private readonly EmailSettings _emailSettings;

        public EmailServices(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }

        public async Task<bool> EnviarEmail(string EmailEntrante, string TituloDeCorreo, string MailText, string urlLogo = null)
        {
            bool response;
            try
            {
                //"\\Templates\\TemplatePrecalifica.html";
                //string FilePath = _hostingEnvironment.ContentRootPath + urlTemplate;

                var builder = new BodyBuilder
                {
                    HtmlBody = MailText
                };


                MimeMessage msg = new MimeMessage();
                msg.Sender = MailboxAddress.Parse(_emailSettings.EmailSaliente);
                msg.To.Add(MailboxAddress.Parse(EmailEntrante));
                msg.Subject = TituloDeCorreo;
                msg.Body = builder.ToMessageBody();

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_emailSettings.ServidorSalienteSmtp, _emailSettings.PuertoDeServidorSaliente, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_emailSettings.EmailSaliente, _emailSettings.ContrasenaEmailSaliente);


                string responseServer = await smtp.SendAsync(msg);
                await smtp.DisconnectAsync(true);
                response = true;
            }
            catch (Exception ex)
            {
                response = false;
            }
            return response;
        }
    }
}
