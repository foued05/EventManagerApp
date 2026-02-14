namespace EventManagerApp.Services
{
    public class UserSessionService
    {
        public string UserName { get; set; }
        public bool IsLoggedIn => !string.IsNullOrEmpty(UserName);
    }
}
