using ApplicationCore.Entities;

namespace ApplicationCore.Services.Interfaces
{
    public interface ITokenService
    {
        string GetUserId();
        QSurveyUser GetUser();
    }
}