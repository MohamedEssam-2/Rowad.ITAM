
using System.Text.Encodings.Web;

namespace Rowad.ITAM.API.Pages
{
    public static class PasswordResetPage
    {
        public static string Generate(string userId, string token)
        {
            var safeUserId = HtmlEncoder.Default.Encode(userId);
            var safeToken = HtmlEncoder.Default.Encode(token);

            return $$"""
            <!DOCTYPE html>
            <html lang="en">

            <head>
                <meta charset="UTF-8">
                <meta name="viewport" content="width=device-width, initial-scale=1.0">

                <title>Reset Password - Rowad.ITAM</title>

                <style>
                    body {
                        font-family: Arial, sans-serif;
                        background-color: #f4f7fb;
                        display: flex;
                        justify-content: center;
                        align-items: center;
                        min-height: 100vh;
                        margin: 0;
                    }

                    .container {
                        background: white;
                        padding: 35px;
                        border-radius: 12px;
                        width: 100%;
                        max-width: 400px;
                        box-shadow: 0 4px 15px rgba(0,0,0,0.08);
                    }

                    h2 {
                        color: #1557a6;
                        text-align: center;
                        margin-bottom: 25px;
                    }

                    input {
                        width: 100%;
                        padding: 12px;
                        margin: 10px 0;
                        box-sizing: border-box;
                        border: 1px solid #ccc;
                        border-radius: 6px;
                        font-size: 15px;
                    }

                    button {
                        width: 100%;
                        padding: 13px;
                        margin-top: 15px;
                        background: #1769d2;
                        color: white;
                        border: none;
                        border-radius: 6px;
                        cursor: pointer;
                        font-size: 16px;
                    }

                    button:hover {
                        background: #1557a6;
                    }

                    button:disabled {
                        background: #999;
                        cursor: not-allowed;
                    }

                    #message {
                        text-align: center;
                        margin-top: 15px;
                        font-size: 14px;
                    }
                </style>
            </head>

            <body>

                <div class="container">

                    <h2>Reset Your Password</h2>

                    <form id="resetForm">

                        <input
                            type="hidden"
                            id="userId"
                            value="{{safeUserId}}" />

                        <input
                            type="hidden"
                            id="token"
                            value="{{safeToken}}" />

                        <input
                            type="password"
                            id="newPassword"
                            placeholder="New Password"
                            required
                            minlength="6" />

                        <input
                            type="password"
                            id="confirmPassword"
                            placeholder="Confirm New Password"
                            required
                            minlength="6" />

                        <button type="submit" id="submitButton">
                            Reset Password
                        </button>

                    </form>

                    <p id="message"></p>

                </div>

                <script>

                    const resetForm =
                        document.getElementById('resetForm');

                    const message =
                        document.getElementById('message');

                    const submitButton =
                        document.getElementById('submitButton');


                    resetForm.addEventListener('submit', async function (event) {

                        event.preventDefault();

                        const userId =
                            document.getElementById('userId').value;

                        const token =
                            document.getElementById('token').value;

                        console.log("Token from page:", token);  

                        const newPassword =
                            document.getElementById('newPassword').value;

                        const confirmPassword =
                            document.getElementById('confirmPassword').value;


                        // Validate passwords

                        if (newPassword !== confirmPassword) {

                            message.style.color = 'red';

                            message.textContent =
                                'Passwords do not match.';

                            return;
                        }


                        submitButton.disabled = true;

                        submitButton.textContent = 'Processing...';

                        message.textContent = '';


                        try {

                            const response = await fetch(
                                '/api/Authentication/password/reset',
                                {
                                    method: 'POST',

                                    headers: {
                                        'Content-Type': 'application/json',
                                        'Accept': 'application/json'
                                    },

                                    body: JSON.stringify({

                                        userId: userId,

                                        token: token,

                                        newPassword: newPassword,

                                        confirmPassword: confirmPassword

                                    })
                                }
                            );


                            const result = await response.json();


                            if (response.ok) {

                                message.style.color = 'green';

                                message.textContent =
                                    result.data?.message ||
                                    result.data?.Message ||
                                    result.message ||
                                    result.errorMessage ||
                                    'Password has been reset successfully.';

                                resetForm.reset();

                            }
                            else {

                                message.style.color = 'red';

                                message.textContent =
                                    result.errorMessage ||
                                    result.message ||
                                    'Unable to reset password.';

                            }

                        }
                        catch (error) {

                            console.error('Reset Password Error:', error);

                            message.style.color = 'red';

                            message.textContent =
                                'Something went wrong. Please try again.';

                        }
                        finally {

                            submitButton.disabled = false;

                            submitButton.textContent = 'Reset Password';

                        }

                    });

                </script>

            </body>
            </html>
            """;
        }
    }
}
