using System;
using NotificationSystem.Interfaces;
using NotificationSystem.Models;
using NotificationSystem.Services;

namespace NotificationSystem
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Notification System");
            while (true)
            {
                User user = GetUserDetails();
                Notification notification = GetNotificationDetails();
                
                if (!SendSelectedNotification(user, notification))
                    break;
                    
                Console.WriteLine("\n------------------------\n");
            }
            Console.WriteLine("Exiting...");
        }

        static User GetUserDetails()
        {
            string name = GetValidatedInput("Enter your full name: ", "Name is required.", null);
            string email = GetValidatedInput("Enter your email address: ", "Email is required.", s => s.Contains('@') ? null : "Email must contain '@'.");
            string phone = GetValidatedInput("Enter your contact number (10 digits): ", "Phone number is required.", 
                s => s.Length == 10 && long.TryParse(s, out _) ? null : "Phone must be exactly 10 digits.");
            
            return new User(name, email, "+91 " + phone);
        }

        static Notification GetNotificationDetails()
        {
            string message = GetValidatedInput("Enter the message content: ", "Message content is required.", null);
            return new Notification(message);
        }

        static string GetValidatedInput(string prompt, string emptyError, Func<string, string?>? validator)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) { Console.WriteLine(emptyError); continue; }
                
                string? validationError = validator?.Invoke(input);
                if (validationError != null) { Console.WriteLine(validationError); continue; }
                
                return input;
            }
        }

        static bool SendSelectedNotification(User user, Notification notification)
        {
            while (true)
            {
                Console.WriteLine("\n[1] Email  [2] SMS  [3] Both  [4] Exit");
                Console.Write("Select delivery channel: ");
                string choice = Console.ReadLine() ?? "1";

                if (choice == "4") return false;

                if (choice == "1") { DispatchMessage(user, notification, new EmailNotification()); return true; }
                if (choice == "2") { DispatchMessage(user, notification, new SmsNotification()); return true; }
                if (choice == "3") { DispatchMessage(user, notification, new BothNotification()); return true; }
                
                Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.");
            }
        }

        static void DispatchMessage(User user, Notification notification, INotificationSender sender)
        {
            var service = new NotificationService(sender);
            service.NotifyUser(user, notification);
        }
    }
}
