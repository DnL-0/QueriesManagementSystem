using System;
using DSW03A1.BusinessLogic;

namespace DSW03A1.Presentation
{
    public class PresentationLayer
    {
        private UserManager userManager;
        private CaseManager caseManager;

        public PresentationLayer()
        {
            userManager = new UserManager();
            caseManager = new CaseManager();
        }

        static void Main(string[] args)
        {
            PresentationLayer presentation = new PresentationLayer();
            presentation.Run();
        }

        public void Run()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("UJ Student Wellness Case Management System");
            Console.WriteLine("========================================\n");

            while (true)
            {
                if (!userManager.IsUserAuthenticated())
                    ShowLoginMenu();
                else if (userManager.GetCurrentUserRole() == "Student")
                    ShowStudentMenu();
                else
                    ShowAdminMenu();
            }
        }

        private void ShowLoginMenu()
        {
            Console.WriteLine("\n--- LOGIN ---");
            Console.Write("Email: ");
            string email = Console.ReadLine();
            Console.Write("Password: ");
            string password = Console.ReadLine();

            string result = userManager.Authenticate(email, password);

            if (result == "SUCCESS")
            {
                Console.Clear();
                Console.WriteLine($"\nWelcome, {userManager.GetCurrentUserName()}!");
                Console.WriteLine($"Role: {userManager.GetCurrentUserRole()}");
                Console.WriteLine("Login successful!");
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                Console.WriteLine($"\n{result}");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private void ShowStudentMenu()
        {
            Console.Clear();
            Console.WriteLine($"\n--- STUDENT MENU ---");
            Console.WriteLine($"Welcome, {userManager.GetCurrentUserName()}");
            Console.WriteLine("1. View My Cases");
            Console.WriteLine("2. Create New Case");
            Console.WriteLine("3. Logout");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewMyCases();
                    break;
                case "2":
                    CreateNewCase();
                    break;
                case "3":
                    string logoutResult = userManager.Logout();
                    Console.WriteLine($"\n{logoutResult}");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("\nInvalid option!");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    break;
            }
        }

        private void ShowAdminMenu()
        {
            Console.Clear();
            Console.WriteLine($"\n--- ADMINISTRATOR MENU ---");
            Console.WriteLine($"Welcome, {userManager.GetCurrentUserName()}");
            Console.WriteLine("1. View All Cases");
            Console.WriteLine("2. Close a Case");
            Console.WriteLine("3. Delete a Case");
            Console.WriteLine("4. Logout");
            Console.Write("\nSelect option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAllCases();
                    break;
                case "2":
                    CloseCase();
                    break;
                case "3":
                    DeleteCase();
                    break;
                case "4":
                    string logoutResult = userManager.Logout();
                    Console.WriteLine($"\n{logoutResult}");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    break;
                default:
                    Console.WriteLine("\nInvalid option!");
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                    break;
            }
        }

        private void ViewMyCases()
        {
            Console.Clear();
            Console.WriteLine("\n--- MY CASES ---");

            var studentCases = caseManager.GetCurrentUserCases();

            if (studentCases.Count == 0)
                Console.WriteLine("No cases found.");
            else
            {
                Console.WriteLine("Case ID     | Issue Type      | Status");
                Console.WriteLine("----------------------------------------");
                foreach (var c in studentCases)
                    Console.WriteLine($"{c.CaseId,-11} | {c.IssueType,-15} | {c.Status}");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        private void CreateNewCase()
        {
            Console.Clear();
            Console.WriteLine("\n--- CREATE NEW CASE ---");
            Console.WriteLine("Enter the issue type (or type 'cancel' to cancel): ");

            string issueType = Console.ReadLine()?.Trim();
            string result = caseManager.CreateCase(issueType);

            Console.WriteLine($"\n{result}");
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        private void ViewAllCases()
        {
            Console.Clear();
            Console.WriteLine("\n--- ALL CASES ---");

            var allCases = caseManager.GetAllCases();

            if (allCases.Count == 0)
                Console.WriteLine("No cases found.");
            else
            {
                Console.WriteLine("Case ID     | Student Email              | Issue Type      | Status");
                Console.WriteLine("-----------------------------------------------------------------------");
                foreach (var c in allCases)
                    Console.WriteLine($"{c.CaseId,-11} | {c.StudentEmail,-26} | {c.IssueType,-15} | {c.Status}");
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
        }

        private void CloseCase()
        {
            Console.Clear();
            Console.WriteLine("\n--- CLOSE CASE ---");
            Console.Write("Enter Case ID to close: ");
            string caseId = Console.ReadLine();

            var caseToClose = caseManager.GetCaseById(caseId);
            if (caseToClose == null)
            {
                Console.WriteLine("\nCase not found!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            Console.WriteLine($"\nCase Details:");
            Console.WriteLine($"Student: {caseToClose.StudentEmail}");
            Console.WriteLine($"Issue: {caseToClose.IssueType}");
            Console.WriteLine($"Current Status: {caseToClose.Status}");

            Console.Write("\nAre you sure? (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                Console.WriteLine($"\n{caseManager.CloseCase(caseId)}");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                Console.WriteLine("\nOperation cancelled.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        private void DeleteCase()
        {
            Console.Clear();
            Console.WriteLine("\n--- DELETE CASE ---");
            Console.Write("Enter Case ID to delete: ");
            string caseId = Console.ReadLine();

            var caseToDelete = caseManager.GetCaseById(caseId);
            if (caseToDelete == null)
            {
                Console.WriteLine("\nCase not found!");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
                return;
            }

            Console.WriteLine($"\nCase Details:");
            Console.WriteLine($"Student: {caseToDelete.StudentEmail}");
            Console.WriteLine($"Issue: {caseToDelete.IssueType}");
            Console.WriteLine($"Status: {caseToDelete.Status}");

            Console.Write("\nAre you sure? This cannot be undone! (y/n): ");
            if (Console.ReadLine()?.ToLower() == "y")
            {
                Console.WriteLine($"\n{caseManager.DeleteCase(caseId)}");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
            else
            {
                Console.WriteLine("\nOperation cancelled.");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}