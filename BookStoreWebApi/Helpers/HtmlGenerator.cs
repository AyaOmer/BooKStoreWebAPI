namespace BookStoreWebApi.Helpers
{

  
        public static class HtmlGenerator
        {
            public static string GenerateSecurityHtml()
            {
                return @"
                <html>
                <head>
                    <title>Security Check Failed</title>
                    <style>
                        body { font-family: Arial; background:#f4f4f4; padding:40px; }
                        .box { max-width:600px; margin:auto; background:white; padding:25px; 
                               border-radius:8px; box-shadow:0 0 10px rgba(0,0,0,0.1); }
                        h2 { color:#d9534f; }
                    </style>
                </head>
                <body>
                    <div class='box'>
                        <h2>Security Verification Failed</h2>
                        <p>The HMAC signature is invalid.</p>
                        <p>This request cannot be trusted.</p>
                    </div>
                </body>
                </html>";
            }

            public static string GenerateSuccessHtml(string message = "Payment completed successfully!")
            {
                return $@"
                <html>
                <head>
                    <title>Payment Successful</title>
                    <style>
                        body {{ font-family: Arial; background:#e8f7e8; padding:40px; }}
                        .box {{ max-width:600px; margin:auto; background:white; padding:25px; 
                                border-radius:8px; box-shadow:0 0 10px rgba(0,0,0,0.1); }}
                        h2 {{ color:#28a745; }}
                        a {{ display:inline-block; margin-top:20px; padding:10px 20px; 
                             background:#28a745; color:white; text-decoration:none; 
                             border-radius:5px; }}
                    </style>
                </head>
                <body>
                    <div class='box'>
                        <h2>Success</h2>
                        <p>{message}</p>
                        <a href='/'>Return to Home</a>
                    </div>
                </body>
                </html>";
            }
        public static string GenerateFailedHtml(string message = "Payment failed. Please try again.")
        {
            return $@"
        <html>
        <head>
            <title>Payment Failed</title>
            <style>
                body {{ font-family: Arial; background:#fdeaea; padding:40px; }}
                .box {{ max-width:600px; margin:auto; background:white; padding:25px; 
                        border-radius:8px; box-shadow:0 0 10px rgba(0,0,0,0.1); }}
                h2 {{ color:#d9534f; }}
                a {{ display:inline-block; margin-top:20px; padding:10px 20px; 
                     background:#d9534f; color:white; text-decoration:none; 
                     border-radius:5px; }}
            </style>
        </head>
        <body>
            <div class='box'>
                <h2>Payment Failed</h2>
                <p>{message}</p>
                <a href='/'>Return to Home</a>
            </div>
        </body>
        </html>";
        }

    }
}




