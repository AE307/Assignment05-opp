namespace Assignment05_opp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //Circle circle = new Circle(5);
            //circle.DisplayShapeInfo();

            //Rectangle rectangle = new Rectangle(4, 6);
            //rectangle.DisplayShapeInfo();
            #endregion
            #region Q2
            //BasicAuthenticationService authService = new BasicAuthenticationService();
            //Console.Write("Enter username: ");
            //string? username = Console.ReadLine();
            //Console.Write("Enter password: ");
            //string? password = Console.ReadLine();
            //if (authService.AuthenticateUser(username, password))
            //{
            //    Console.Write("Enter role to check authorization: ");
            //    string? role = Console.ReadLine();
            //    authService.AuthorizeUser(username, role);
            //}
            #endregion
            #region Q3
            EmailNotificationService emailService = new EmailNotificationService();
            SmsNotificationService smsService = new SmsNotificationService();
            PushNotificationService pushService = new PushNotificationService();
            emailService.SendNotification("Welcome Ahmed!", "ahmed@icloud.com");
            smsService.SendNotification("Welcome Ahmed!", "01062042584");
            pushService.SendNotification("You have a new message!", "Ahmed’s Device");
            #endregion
        }
    }
}
