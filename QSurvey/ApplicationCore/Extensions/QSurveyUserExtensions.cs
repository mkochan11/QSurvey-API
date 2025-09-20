using ApplicationCore.Entities;

namespace ApplicationCore.Extensions
{
    public static class QSurveyUserExtensions
    {
        public static bool IsAdmin(this QSurveyUser user)
        {
            return user.Roles.Contains("Admin");
        }
    }
}
