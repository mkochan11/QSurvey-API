using ApplicationCore.Requests.Question;

namespace ApplicationCore.Requests.Survey
{
    public class SaveSurveyRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<SaveSurveyQuestionRequest> Questions { get; set; }
    }
}
