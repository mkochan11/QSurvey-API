using ApplicationCore.Entities;
using ApplicationCore.Exceptions;
using ApplicationCore.Extensions;
using ApplicationCore.Requests.Question;
using ApplicationCore.Services.Interfaces;
using ApplicationCore.Specifications;
using ApplicationCore.WebModels.Question;
using DataModel.Entities;
using DataModel.Enums;

namespace ApplicationCore.Services
{
    public class QuestionService : IQuestionService
    {
        private readonly IRepository<Question> _questionRepository;
        private readonly IRepository<Survey> _surveyRepository;
        private readonly IRepository<AnswerOption> _answerOptionRepository;

        public QuestionService(
            IRepository<Question> questionRepository,
            IRepository<Survey> surveyRepository,
            IRepository<AnswerOption> answerOptionRepository)
        {
            _questionRepository = questionRepository;
            _surveyRepository = surveyRepository;
            _answerOptionRepository = answerOptionRepository;
        }

        public async Task DeleteQuestionAsync(int questionId, QSurveyUser user)
        {
            var question = await _questionRepository.FirstOrDefaultAsync(new QuestionWithAnswersSpecification(questionId))
        ?? throw new NotFoundException($"Question with Id {questionId} was not found.");

            var survey = await _surveyRepository.GetByIdAsync(question.SurveyId);
            if (survey == null)
                throw new NotFoundException($"Survey for question {questionId} not found.");

            if (survey.AuthorId != user.Id && !user.IsAdmin())
                throw new UnauthorizedAccessException("You do not have permission to delete this question.");

            if (question.AnswerOptions?.Any() == true)
            {
                foreach (var option in question.AnswerOptions.ToList())
                {
                    await _answerOptionRepository.DeleteAsync(option);
                }
                question.AnswerOptions.Clear();
            }

            await _questionRepository.DeleteAsync(question);
        }

        /// <summary>
        /// Saves a question to the specified survey.
        /// </summary>
        public async Task<QuestionWebModel> SaveQuestionAsync(SaveQuestionRequest request, QSurveyUser user)
        {
            if (request.Order < 1)
            {
                throw new BadRequestException("Order must be greater than 0.");
            }

            var _spec = new CreatorSurveyByIdSpecification(user.Id, request.SurveyId);
            var survey = await _surveyRepository.FirstOrDefaultAsync(_spec);

            if (survey == null)
            {
                throw new NotFoundException($"Survey with Id {request.SurveyId} was not found.");
            }

            if (request.QuestionType == 1 || request.QuestionType == 2)
            {
                var answerOptions = new List<AnswerOption>();

                if (request.AnswerOptions == null || !request.AnswerOptions.Any())
                {
                    throw new BadRequestException("Answer options are required for this question type.");
                }

                foreach (var option in request.AnswerOptions)
                {
                    if (string.IsNullOrWhiteSpace(option))
                    {
                        throw new BadRequestException("Answer options cannot be empty.");
                    }

                    answerOptions.Add(new AnswerOption
                    {
                        Content = option,
                    });
                }

                var newQuestion = new Question
                {
                    SurveyId = request.SurveyId,
                    QuestionType = (QuestionType)Enum.ToObject(typeof(QuestionType), request.QuestionType),
                    Content = request.Content,
                    IsRequired = request.IsRequired,
                    Order = request.Order,
                    AnswerOptions = answerOptions
                };

                await ReorderQuestions(newQuestion);

                await _questionRepository.AddAsync(newQuestion);

                return newQuestion.PrepareQuestionWebModel();
            }
            else if (request.QuestionType == 3)
            {
                var newQuestion = new Question
                {
                    SurveyId = request.SurveyId,
                    QuestionType = (QuestionType)Enum.ToObject(typeof(QuestionType), request.QuestionType),
                    Content = request.Content,
                    IsRequired = request.IsRequired,
                    Order = request.Order,
                };

                await ReorderQuestions(newQuestion);

                await _questionRepository.AddAsync(newQuestion);

                return newQuestion.PrepareQuestionWebModel();
            }
            else
            {
                throw new BadRequestException("Invalid question type provided.");
            }
        }

        /// <summary>
        /// Updates an existing question and its answer options in the survey.
        /// </summary>
        public async Task<QuestionWebModel> UpdateQuestionAsync(UpdateQuestionRequest request, QSurveyUser user)
        {
            if (request.Order < 1)
                throw new BadRequestException("Order must be greater than 0.");

            if (!Enum.IsDefined(typeof(QuestionType), request.QuestionType))
                throw new BadRequestException("Invalid question type provided.");

            var question = await _questionRepository.FirstOrDefaultAsync(new QuestionWithAnswersSpecification(request.QuestionId));

            if (question == null)
                throw new NotFoundException($"Question with Id {request.QuestionId} was not found.");

            var newQuestionType = (QuestionType)request.QuestionType;

            question.Content = request.Content;
            question.QuestionType = newQuestionType;
            question.IsRequired = request.IsRequired;
            question.Order = request.Order;

            if (newQuestionType is QuestionType.SingleChoice or QuestionType.MultiChoice)
            {
                if (request.AnswerOptions == null || !request.AnswerOptions.Any())
                    throw new BadRequestException("Answer options are required for this question type.");

                var existingOptions = question.AnswerOptions?.ToList() ?? new List<AnswerOption>();
                var requestOptionIds = request.AnswerOptions.Where(o => o.AnswerOptionId.HasValue).Select(o => o.AnswerOptionId.Value).ToHashSet();

                foreach (var optionReq in request.AnswerOptions)
                {
                    if (string.IsNullOrWhiteSpace(optionReq.Content))
                        throw new BadRequestException("Answer options cannot be empty.");

                    if (optionReq.AnswerOptionId.HasValue)
                    {
                        var existing = existingOptions.FirstOrDefault(a => a.Id == optionReq.AnswerOptionId.Value);
                        if (existing != null && existing.Content != optionReq.Content)
                        {
                            existing.Content = optionReq.Content;
                            await _answerOptionRepository.UpdateAsync(existing);
                        }
                    }
                    else
                    {
                        var newOption = new AnswerOption
                        {
                            Content = optionReq.Content,
                            QuestionId = question.Id
                        };
                        await _answerOptionRepository.AddAsync(newOption);
                        question.AnswerOptions?.Add(newOption);
                    }
                }

                var toDelete = existingOptions.Where(a => !requestOptionIds.Contains(a.Id)).ToList();
                foreach (var option in toDelete)
                {
                    await _answerOptionRepository.DeleteAsync(option);
                }

                if (question.AnswerOptions != null)
                {
                    question.AnswerOptions.RemoveAll(a => toDelete.Any(d => d.Id == a.Id));
                }
            }
            else if (newQuestionType == QuestionType.Text)
            {
                if (question.AnswerOptions?.Any() == true)
                {
                    foreach (var option in question.AnswerOptions.ToList())
                    {
                        await _answerOptionRepository.DeleteAsync(option);
                    }
                    question.AnswerOptions.Clear();
                }
            }

            await ReorderQuestions(question);

            await _questionRepository.UpdateAsync(question);

            return question.PrepareQuestionWebModel();
        }


        /// <summary>
        /// Reorders questions in the survey based on the new question's order.
        /// </summary>
        private async Task ReorderQuestions(Question newQuestion)
        {
            var _spec = new QuestionBySurveyIdSpecification(newQuestion.SurveyId);
            var questions = await _questionRepository.ListAsync(_spec);

            questions = questions.Except([newQuestion]).ToList();

            if (questions.Count != 0)
            {
                foreach (var question in questions)
                {
                    if (question.Order >= newQuestion.Order)
                    {
                        question.Order++;
                        await _questionRepository.UpdateAsync(question);
                    }
                }
            }

            var allQuestions = await _questionRepository.ListAsync(_spec);
            var orderedQuestions = allQuestions
                .OrderBy(q => q.Order)
                .ToList();

            int expectedOrder = 1;
            foreach (var question in orderedQuestions)
            {
                if (question.Order != expectedOrder)
                {
                    question.Order = expectedOrder;
                    await _questionRepository.UpdateAsync(question);
                }
                expectedOrder++;
            }
        }
    }
}