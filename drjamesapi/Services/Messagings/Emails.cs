using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using drjamesapi.Data;
using drjamesapi.Helpers;
using drjamesapi.Model;
using drjamesapi.Model.DTO;
using drjamesapi.Models;
using drjamesapi.Services.IServices.Messagings;
using MailKit.Net.Smtp;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics.Internal;
using MimeKit;
using System.Data;
using System.Net;
//using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Security.AccessControl;

namespace drjamesapi.Services.Messagings
{
    public class Emails : IEMailService
    {
        private readonly EmailSettings _emailSettings;
        private ILogger<Emails> _logger;
        /// <summary>
        /// Email constructor for service injection
        /// </summary>
        /// <param name="emailSettings"></param>
        /// <param name="logger"></param>
        public Emails(EmailSettings emailSettings, ILogger<Emails> logger)
        {
            _emailSettings = emailSettings;
            _logger = logger;
        }

        /// <summary>
        /// Send Mail for contact us to admin
        /// </summary>
        /// <param name="requestDTO">ContactUs details</param>
        /// <returns></returns>
        //        public async Task<string> SendMailContactUsToAdmin(ContactRequestDTO requestDTO)
        //        {
        //            string messageStatus = "";
        //            #region mailBody
        //            string mailBody1 = @"<!DOCTYPE html>
        //<html>
        //<head>
        //    <meta charset='UTF-8'>
        //    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
        //    <title>Contact Request</title>
        //    <style>
        //        body {
        //            font-family: Arial, sans-serif;
        //            background-color: #ffffff;
        //            color: #000000;
        //            margin: 0;
        //            padding: 0;
        //        }
        //        .container {
        //            max-width: 600px;
        //            margin: 20px auto;
        //            border: 1px solid #ddd;
        //            padding: 15px;
        //        }
        //        h2 {
        //           text-align: center;
        //            font-size: 18px;
        //            margin-bottom: 10px;
        //            border-bottom: 1px solid #ddd;
        //            padding-bottom: 5px;
        //        }
        //        p {
        //            margin: 6px 0;
        //            font-size: 14px;
        //        }
        //        .details {
        //            margin-top: 10px;
        //            padding: 10px;
        //            background: #f9f9f9;
        //            border: 1px solid #eee;
        //        }
        //    </style>
        //</head>
        //<body>
        //    <div class='container'>
        //        <h2>Contact Request</h2>
        //        <p>Dear Admin,</p>
        //        <p>You have received a new contact request. Here are the details:</p>

        //        <div class='details'>
        //            <p><strong>First Name:</strong> " + requestDTO.FirstName + @"</p>
        //            <p><strong>Last Name:</strong> " + requestDTO.LastName + @"</p>
        //            <p><strong>Email:</strong> " + requestDTO.Email + @"</p>
        //            <p><strong>Phone:</strong> " + requestDTO.PhoneNumber + @"</p>
        //            <p><strong>Message:</strong>" + requestDTO.Message + @"</p>
        //        </div>
        //    </div>
        //</body>
        //</html>";

        //            #endregion

        //            MimeMessage mail = new MimeMessage();

        //            foreach (var email in _emailSettings.toEmail.Split(',', StringSplitOptions.RemoveEmptyEntries))
        //            {
        //                mail.To.Add(new MailboxAddress("Dr James Admin", email.Trim()));
        //            }

        //            mail.Cc.Add(new MailboxAddress("Dr James Admin", _emailSettings.ccEmail));
        //            mail.From.Add(new MailboxAddress(_emailSettings.fromName, _emailSettings.from));
        //            mail.Subject = "Dr James Products - Contact Us";

        //            var builder = new BodyBuilder
        //            {
        //                HtmlBody = mailBody1
        //            };

        //            mail.Body = builder.ToMessageBody();

        //            using (var client = new SmtpClient())
        //            {
        //                try
        //                {
        //                    await ConnectAsync(client);
        //                    await client.AuthenticateAsync(_emailSettings.userName, _emailSettings.password);
        //                    string msg = await client.SendAsync(mail);
        //                    messageStatus = "Sent";
        //                }
        //                catch (Exception ex)
        //                {
        //                    _logger.LogError("Email Service : SendMailContactUsToAdmin " + ex.Message);
        //                    messageStatus = ex.Message;
        //                }
        //                finally
        //                {
        //                    await client.DisconnectAsync(true);
        //                }
        //            }
        //            return messageStatus;
        //        }
       public async Task<string> SendMailContactUsToAdmin(ContactRequestDTO r)
        {
            string messageStatus = "";

            string E(string s) => WebUtility.HtmlEncode(s);

            string mailBody = $@"
<div style='font-family:Arial,sans-serif;max-width:600px;margin:auto;border:1px solid #ddd;padding:15px'>
  <h2 style='text-align:center;font-size:18px;border-bottom:1px solid #ddd;padding-bottom:5px'>Contact Request</h2>
  <p>Dear Admin,</p>
  <p>You have received a new contact request:</p>
  <div style='padding:10px;background:#f9f9f9;border:1px solid #eee'>
    <p><strong>Name:</strong> {E($"{r.FirstName} {r.LastName}".Trim())}</p>
    <p><strong>Email:</strong> {E(r.Email)}</p>
    <p><strong>Phone:</strong> {E(r.PhoneNumber)}</p>
    <p><strong>Message:</strong><br>{E(r.Message).Replace("\n", "<br>")}</p>
  </div>
</div>";

            var mail = new MimeMessage();
            foreach (var email in _emailSettings.toEmail.Split(',', StringSplitOptions.RemoveEmptyEntries))
                mail.To.Add(new MailboxAddress("Dr James Admin", email.Trim()));

            mail.From.Add(new MailboxAddress(_emailSettings.fromName, _emailSettings.from));

            if (MailboxAddress.TryParse(r.Email, out var replyTo))
                mail.ReplyTo.Add(replyTo);

            mail.Subject = "Dr James Products - Contact Us";
            mail.Body = new BodyBuilder { HtmlBody = mailBody }.ToMessageBody();

            using var client = new SmtpClient();
            try
            {
                await ConnectAsync(client);
                await client.AuthenticateAsync(_emailSettings.userName, _emailSettings.password);
                await client.SendAsync(mail);
                messageStatus = "Sent";
            }
            catch (Exception ex)
            {
                _logger.LogError("Email Service : SendMailContactUsToAdmin " + ex.Message);
                messageStatus = ex.Message;
            }
            finally
            {
                if (client.IsConnected)
                    await client.DisconnectAsync(true);
            }
            return messageStatus;
        }
        /// <summary>
        /// Alert admin when a product code has been verified too many times (10 or more)
        /// </summary>
        public async Task<string> SendMailProductCodeLimitToAdmin(string code, string siteName, string verifiedIp, string city, string country, DateTime verifiedOn)
        {
            string messageStatus = "";
            string location = string.Join(",", new[] { city, country }.Where(x => !string.IsNullOrWhiteSpace(x)));
            string mailBody = "<p>Hi Admin,</p>" +
                "<p>You have received a Code Verification 10 times or more. Please check in the Admin Panel.</p>" +
                "<p>The Code Details are :<br>" +
                "Code : " + System.Net.WebUtility.HtmlEncode(code) + "<br>" +
                "Site Name : " + System.Net.WebUtility.HtmlEncode(siteName) + "<br>" +
                "Last Verified IP : " + System.Net.WebUtility.HtmlEncode(verifiedIp) + "<br>" +
                "Last Verified Location : " + System.Net.WebUtility.HtmlEncode(location) + "<br>" +
                "Last Verified On : " + verifiedOn.ToString("dd-MMM-yyyy hh:mm tt") + "</p>" +
                "<p>Regards,<br>Web Master</p>";

            MimeMessage mail = new MimeMessage();
            foreach (var email in _emailSettings.toEmail.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                mail.To.Add(new MailboxAddress("Dr James Admin", email.Trim()));
            }
            mail.From.Add(new MailboxAddress(_emailSettings.fromName, _emailSettings.from));
            mail.Subject = "Dr James Code Exceed Limit Enquiry";
            mail.Body = new BodyBuilder { HtmlBody = mailBody }.ToMessageBody();

            using (var client = new SmtpClient())
            {
                try
                {
                    await ConnectAsync(client);
                    await client.AuthenticateAsync(_emailSettings.userName, _emailSettings.password);
                    await client.SendAsync(mail);
                    messageStatus = "Sent";
                }
                catch (Exception ex)
                {
                    _logger.LogError("Email Service : SendMailProductCodeLimitToAdmin " + ex.Message);
                    messageStatus = ex.Message;
                }
                finally
                {
                    if (client.IsConnected)
                        await client.DisconnectAsync(true);
                }
            }
            return messageStatus;
        }

        /// <summary>
        /// Port 465 = implicit SSL, any other port with EnableSsl = STARTTLS (e.g. 587), otherwise plain.
        /// </summary>
        private async Task ConnectAsync(SmtpClient client)
        {
            var option = !_emailSettings.enableSsl
                ? MailKit.Security.SecureSocketOptions.Auto
                : _emailSettings.port == 465
                    ? MailKit.Security.SecureSocketOptions.SslOnConnect
                    : MailKit.Security.SecureSocketOptions.StartTls;
            client.CheckCertificateRevocation = _emailSettings.checkCertificateRevocation;
            await client.ConnectAsync(_emailSettings.host, _emailSettings.port, option);
        }

    }
}
