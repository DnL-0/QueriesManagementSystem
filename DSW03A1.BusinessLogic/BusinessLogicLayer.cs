using System;
using System.Collections.Generic;
using DSW03A1.DataAccess;

namespace DSW03A1.BusinessLogic
{
    public class BusinessLogicLayer
    {
        static void Main(string[] args) { }
    }

    public class User
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }

        public User(string email, string password, string name, string role)
        {
            Email = email;
            Password = password;
            Name = name;
            Role = role;
        }
    }

    public class Case
    {
        public string CaseId { get; set; }
        public string StudentEmail { get; set; }
        public string IssueType { get; set; }
        public string Status { get; set; }

        public Case(string caseId, string studentEmail, string issueType, string status)
        {
            CaseId = caseId;
            StudentEmail = studentEmail;
            IssueType = issueType;
            Status = status;
        }
    }

    public class SessionManager
    {
        private static SessionManager instance;
        private User currentUser;
        private bool isAuthenticated;

        private SessionManager()
        {
            isAuthenticated = false;
            currentUser = null;
        }

        public static SessionManager GetInstance()
        {
            if (instance == null)
                instance = new SessionManager();
            return instance;
        }

        public string Login(User user)
        {
            if (user == null)
                return "Login failed: User not found";

            currentUser = user;
            isAuthenticated = true;
            return "SUCCESS";
        }

        public string Logout()
        {
            currentUser = null;
            isAuthenticated = false;
            return "Logged out successfully!";
        }

        public bool IsAuthenticated()
        {
            return isAuthenticated;
        }

        public string GetCurrentUserRole()
        {
            return currentUser?.Role;
        }

        public string GetCurrentUserName()
        {
            return currentUser?.Name;
        }

        public string GetCurrentUserEmail()
        {
            return currentUser?.Email;
        }

        public User GetCurrentUser()
        {
            return currentUser;
        }
    }

    public static class ValidationHelper
    {
        public static readonly HashSet<string> ValidStatuses = new HashSet<string>
        {
            "Open", "Closed", "In Progress", "Resolved", "Pending"
        };

        public static bool ValidateCaseRecord(string[] fields, out Case validCase, out string errorMessage)
        {
            validCase = null;
            errorMessage = null;

            if (fields.Length < 4)
            {
                errorMessage = "Invalid field count";
                return false;
            }

            string caseId = fields[0]?.Trim();
            string studentEmail = fields[1]?.Trim();
            string issueType = fields[2]?.Trim();
            string status = fields[3]?.Trim();

            if (string.IsNullOrEmpty(caseId) || !caseId.StartsWith("C"))
            {
                errorMessage = "Invalid case ID";
                return false;
            }

            if (string.IsNullOrEmpty(studentEmail) || !studentEmail.Contains("@uj.ac.za"))
            {
                errorMessage = "Invalid student email";
                return false;
            }

            if (string.IsNullOrEmpty(issueType))
            {
                errorMessage = "Issue type cannot be empty";
                return false;
            }

            if (string.IsNullOrEmpty(status) || !ValidStatuses.Contains(status))
            {
                errorMessage = "Invalid status";
                return false;
            }

            validCase = new Case(caseId, studentEmail, issueType, status);
            return true;
        }
    }

    public class UserManager
    {
        private List<User> users;
        private DataAccessLayer dal;
        private SessionManager session;

        public UserManager()
        {
            dal = new DataAccessLayer();
            session = SessionManager.GetInstance();
            LoadUsers();
        }

        private void LoadUsers()
        {
            users = new List<User>();
            var rawUsers = dal.ReadUsers();

            foreach (var rawUser in rawUsers)
            {
                if (rawUser.Length >= 4)
                {
                    users.Add(new User(
                        rawUser[0].Trim(),
                        rawUser[1].Trim(),
                        rawUser[2].Trim(),
                        rawUser[3].Trim()
                    ));
                }
            }
        }

        public string Authenticate(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return "Email and password cannot be empty!";

            foreach (var user in users)
            {
                if (user.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && user.Password == password)
                {
                    session.Login(user);
                    return "SUCCESS";
                }
            }

            return "Invalid credentials!";
        }

        public string Logout()
        {
            return session.Logout();
        }

        public bool IsUserAuthenticated()
        {
            return session.IsAuthenticated();
        }

        public string GetCurrentUserRole()
        {
            return session.GetCurrentUserRole();
        }

        public string GetCurrentUserName()
        {
            return session.GetCurrentUserName();
        }

        public string GetCurrentUserEmail()
        {
            return session.GetCurrentUserEmail();
        }

        public User GetCurrentUser()
        {
            return session.GetCurrentUser();
        }
    }

    public class CaseManager
    {
        private List<Case> cases;
        private List<string[]> rawCases;
        private DataAccessLayer dal;
        private UserManager userManager;

        public CaseManager()
        {
            dal = new DataAccessLayer();
            userManager = new UserManager();
            LoadCases();
        }

        private void LoadCases()
        {
            cases = new List<Case>();
            rawCases = dal.ReadCases();

            foreach (var rawCase in rawCases)
            {
                if (ValidationHelper.ValidateCaseRecord(rawCase, out Case validCase, out _))
                    cases.Add(validCase);
            }
        }

        public List<Case> GetAllCases() => new List<Case>(cases);

        public List<Case> GetCurrentUserCases()
        {
            return cases.FindAll(c => c.StudentEmail.Equals(userManager.GetCurrentUserEmail(), StringComparison.OrdinalIgnoreCase));
        }

        public Case GetCaseById(string caseId)
        {
            return cases.Find(c => c.CaseId.Equals(caseId, StringComparison.OrdinalIgnoreCase));
        }

        public string CreateCase(string issueType)
        {
            if (!userManager.IsUserAuthenticated())
                return "You must be logged in to create a case!";

            if (string.IsNullOrEmpty(issueType))
                return "Issue type cannot be empty!";

            if (issueType.ToLower() == "cancel")
                return "Case creation cancelled.";

            string studentEmail = userManager.GetCurrentUserEmail();
            string newCaseId = dal.GetNextCaseId(rawCases);
            Case newCase = new Case(newCaseId, studentEmail, issueType, "Open");
            cases.Add(newCase);

            string[] newRawCase = new string[] { newCaseId, studentEmail, issueType, "Open" };
            rawCases.Add(newRawCase);

            return dal.WriteCases(rawCases)
                ? $"Case created successfully!\nCase ID: {newCaseId}\nIssue Type: {issueType}\nStatus: Open"
                : "Failed to create case.";
        }

        public string CloseCase(string caseId)
        {
            if (!userManager.IsUserAuthenticated())
                return "You must be logged in to close a case!";

            Case caseToClose = GetCaseById(caseId);

            if (caseToClose == null)
                return "Case not found!";

            if (caseToClose.Status == "Closed")
                return "This case is already closed!";

            caseToClose.Status = "Closed";

            for (int i = 0; i < rawCases.Count; i++)
            {
                if (rawCases[i].Length > 0 && rawCases[i][0] == caseId)
                {
                    rawCases[i][3] = "Closed";
                    break;
                }
            }

            return dal.WriteCases(rawCases) ? "Case closed successfully!" : "Failed to close case!";
        }

        public string DeleteCase(string caseId)
        {
            if (!userManager.IsUserAuthenticated())
                return "You must be logged in to delete a case!";

            Case caseToDelete = GetCaseById(caseId);

            if (caseToDelete == null)
                return "Case not found!";

            if (caseToDelete.Status != "Open")
                return $"ERROR: Cannot delete a case with status '{caseToDelete.Status}'. Only open cases can be deleted.";

            cases.RemoveAll(c => c.CaseId == caseId);

            for (int i = 0; i < rawCases.Count; i++)
            {
                if (rawCases[i].Length > 0 && rawCases[i][0] == caseId)
                {
                    rawCases.RemoveAt(i);
                    break;
                }
            }

            return dal.WriteCases(rawCases) ? "Case deleted successfully!" : "Failed to delete case!";
        }
    }
}