namespace ApplicationCore.Requests.Survey
{
    public class SubmitSurveyRequest
    {
        public int SurveyId { get; set; }
        public List<Dictionary<string, object>> Responses { get; set; } = [];
    }
}
