using System;
using System.Net;
using System.Net.Mail;

namespace Mozo.Comun.Helper.util
{
    public class Email
    {

       public static void  Send(string NoToCorreo, string NoSubject, string NoBody, string NoFromCorreo, string NoFromCorreoClave)
        {
            try
            {
                // Credentials
                NetworkCredential credentials = new NetworkCredential(NoFromCorreo, NoFromCorreoClave);

                // Mail message
                MailMessage mail = new MailMessage()
                {
                    From = new MailAddress(NoToCorreo),
                    SubjectEncoding = System.Text.Encoding.UTF8,
                    BodyEncoding = System.Text.Encoding.UTF8,
                    //IsBodyHtml = true,
                    Subject = NoSubject,
                    Body = NoBody
                };

                //myMail.SubjectEncoding = System.Text.Encoding.UTF8;

                mail.To.Add(new MailAddress(NoToCorreo));

                // Smtp client
                SmtpClient client = new SmtpClient()
                {
                    Port = 587,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Host = "smtp.gmail.com",
                    EnableSsl = true,
                    Credentials = credentials
                };
                // Send it...

                client.Send(mail);
            }
            catch (Exception ex)
            {
                throw ex;
            }
         
        }

    }





}