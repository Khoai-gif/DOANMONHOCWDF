using System;
using System.Net;
using System.Net.Mail;

namespace DOANMONHOC.DAL
{
    public static class HelpersDAL
    {
        public static void SendOTP(string targetEmail, string otpCode)
        {
            string fromEmail = "nghialoptam@gmail.com";

            string appPassword = "puorikalriaajvch";

            MailMessage mail = new()
            {
                From = new MailAddress(fromEmail)
            };

            mail.To.Add(targetEmail);

            mail.Subject = "Mã OTP";

            mail.Body = "Mã OTP của bạn là: " + otpCode;

            SmtpClient smtp = new("smtp.gmail.com", 587)
            {
                EnableSsl = true,

                UseDefaultCredentials = false,

                Credentials = new NetworkCredential(
                    fromEmail,
                    appPassword
                )
            };

            smtp.Send(mail);
        }
    }
}