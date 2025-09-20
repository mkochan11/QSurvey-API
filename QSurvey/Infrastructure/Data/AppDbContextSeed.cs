using DataModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class AppDbContextSeed
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (!await context.Surveys.AnyAsync())
            {
                var surveys = GetPreconfiguredSurveys();
                await context.Surveys.AddRangeAsync(surveys);
                await context.SaveChangesAsync();
            }

            if (!await context.Questions.AnyAsync())
            {
                var questions = GetPreconfiguredQuestions();
                await context.Questions.AddRangeAsync(questions);
                await context.SaveChangesAsync();
            }

            if (!await context.AnswerOptions.AnyAsync())
            {
                var answerOptions = GetPreconfiguredAnswerOptions();
                await context.AnswerOptions.AddRangeAsync(answerOptions);
                await context.SaveChangesAsync();
            }
        }

        private static List<Survey> GetPreconfiguredSurveys()
        {
            return
            [
                new Survey
                {
                    AuthorId = "1",
                    Title = "Customer Satisfaction Survey",
                    Description = "A survey to measure customer satisfaction.",
                    CreationDate = DateTime.UtcNow,
                    ModificationDate = DateTime.UtcNow
                },
                new Survey
                {
                    AuthorId = "2",
                    Title = "Employee Feedback Survey",
                    Description = "A survey to gather feedback from employees.",
                    CreationDate = DateTime.UtcNow,
                    ModificationDate = DateTime.UtcNow
                }
            ];
        }

        private static List<Question> GetPreconfiguredQuestions()
        {
            return
            [
                new Question
                {
                    SurveyId = 1,
                    Content = "How satisfied are you with our service?",
                    QuestionType = DataModel.Enums.QuestionType.SingleChoice,
                    IsRequired = true
                },
                new Question
                {
                    SurveyId = 1,
                    Content = "What can we improve?",
                    QuestionType = DataModel.Enums.QuestionType.Text,
                    IsRequired = false
                },
                new Question
                {
                    SurveyId = 2,
                    Content = "How would you rate your work environment?",
                    QuestionType = DataModel.Enums.QuestionType.SingleChoice,
                    IsRequired = true
                }
            ];
        }

        private static List<AnswerOption> GetPreconfiguredAnswerOptions()
        {
            return
            [
                new AnswerOption
                {
                    QuestionId = 1,
                    Content = "Very Satisfied"
                },
                new AnswerOption
                {
                    QuestionId = 1,
                    Content = "Satisfied"
                },
                new AnswerOption
                {
                    QuestionId = 1,
                    Content = "Neutral"
                },
                new AnswerOption
                {
                    QuestionId = 1,
                    Content = "Dissatisfied"
                },
                new AnswerOption
                {
                    QuestionId = 1,
                    Content = "Very Dissatisfied"
                },
                new AnswerOption
                {
                    QuestionId = 3,
                    Content = "Excellent"
                },
                new AnswerOption
                {
                    QuestionId = 3,
                    Content = "Good"
                },
                new AnswerOption
                {
                    QuestionId = 3,
                    Content = "Average"
                },
                new AnswerOption
                {
                    QuestionId = 3,
                    Content = "Poor"
                }
            ];
        }
    }
}