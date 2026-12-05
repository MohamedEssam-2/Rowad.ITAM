using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Comman.EmailTemplates
{
    public static class PasswordResetEmailTemplate
    {
        public static string Generate(string resetLink)
        {
            var safeLink = HtmlEncoder.Default.Encode(resetLink);

            return $@"
        <!DOCTYPE html>
        <html>
        <body style='font-family:Arial; background-color:#f4f7fb; padding:30px;'>

            <div style='max-width:600px; margin:auto; background:white;
                        padding:30px; border-radius:12px;'>

                <h1 style='color:#1557a6;'>Rowad.ITAM</h1>

                <h2>Reset Your Password</h2>

                <p>
                    Hello,<br><br>
                    We received a request to reset your password.
                    Click below to create a new password.
                </p>

                <div style='text-align:center; margin:30px;'>
                    <a href='{safeLink}'
                       style='background:#1769d2; color:white;
                              padding:14px 30px; text-decoration:none;
                              border-radius:7px;'>
                        Reset Password
                    </a>
                </div>

                <p style='color:#777;'>
                    This link will expire in 1 hour.
                    If you didn't request this, ignore this email.
                </p>

                <hr>

                <p>Best regards,<br><strong>Rowad.ITAM Team</strong></p>

            </div>
        </body>
        </html>";
        }
    }
}

