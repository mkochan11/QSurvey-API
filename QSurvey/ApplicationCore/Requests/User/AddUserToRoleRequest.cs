namespace ApplicationCore.Requests.User
{
    public class AddUserToRoleRequest
    {
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public string[] Roles { get; set; }
    }
}