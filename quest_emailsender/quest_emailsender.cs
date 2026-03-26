using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.IO;

namespace quest_emailsender
{
    public class emailsender
    {
        public String error_mail;

        public bool sender(String from, String to, String cc, String bcc, String subject, String text, String html)
        {
            try
            {
                int i;
                MailMessage correo1 = new MailMessage();
                SmtpClient smtp1 = new SmtpClient();
                if (from == "") return false;
                else correo1.From = new MailAddress(from);
                if (to == "") return false;
                else
                {
                    string[] para = Regex.Split(to, ",");
                    for (i = 0; i < para.Length; i++)
                    {
                        if (para[i].ToString() != "") correo1.To.Add(para[i]);
                    }
                }
                if (cc != "")
                {
                    string[] copias = Regex.Split(cc, ",");
                    for (i = 0; i < copias.Length; i++)
                    {
                        if (copias[i] != "") correo1.CC.Add(copias[i]);
                    }
                }
                if (bcc != "")
                {
                    string[] hiden_copias = Regex.Split(bcc, ",");
                    for (i = 0; i < hiden_copias.Length; i++)
                    {
                        if (hiden_copias[i] != "") correo1.Bcc.Add(hiden_copias[i]);
                    }
                }
                correo1.Subject = subject;
                AlternateView item = AlternateView.CreateAlternateViewFromString(text, null, "text/plain");
                AlternateView view2 = AlternateView.CreateAlternateViewFromString(html, null, "text/html");
                correo1.Body = "";
                correo1.IsBodyHtml = true;
                correo1.AlternateViews.Add(item);
                correo1.AlternateViews.Add(view2);
                correo1.Priority = MailPriority.Normal;

                if (File.Exists(System.Web.HttpContext.Current.Server.MapPath("~/txt/db_location.txt")))
                {
                    using (StreamReader sr = new StreamReader(System.Web.HttpContext.Current.Server.MapPath("~/txt/db_location.txt")))
                    {
                        String lo = sr.ReadToEnd().Trim();
                        if (lo == "pc")
                        {
                            smtp1.Host = "smtp2.carone.com.mx";
                            smtp1.Port = 425;
                        }
                        else if (lo == "server")
                        {
                            smtp1.Host = "192.168.11.190";
                            smtp1.Port = 25;
                        }
                    }
                }
                else
                {
                    error_mail = "Archivo db_location.txt no existe o no puede abrirlo.";
                    return false;
                }

                smtp1.Credentials = new NetworkCredential(from, "ansinas");
                smtp1.Send(correo1);
                correo1 = null;
                smtp1 = null;
                item = null;
                view2 = null;
                return true;
            }
            catch (Exception er)
            {
                error_mail = er.ToString();
                return false;
            }
        }




    }
}
