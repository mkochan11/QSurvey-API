using ApplicationCore.Entities;
using ApplicationCore.Exceptions;
using ApplicationCore.Extensions;
using ApplicationCore.Requests.Question;
using ApplicationCore.Requests.Survey;
using ApplicationCore.Services.Interfaces;
using ApplicationCore.Specifications;
using ApplicationCore.WebModels.Answer;
using ApplicationCore.WebModels.Question;
using ApplicationCore.WebModels.Survey;
using DataModel.Entities;
using DataModel.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace ApplicationCore.Services
{
    public class SurveyService : ISurveyService
    {
        private readonly IRepository<Survey> _surveyRepository;
        private readonly IRepository<SurveyResponse> _surveyResponseRepository;
        private readonly IRepository<CheckedAnswer> _checkedAnswerRepository;
        private readonly IRepository<TextAnswer> _textAnswerRepository;

        private readonly IQuestionService _questionService;
        private readonly ITokenService _tokenService;

        public SurveyService(
            IRepository<Survey> surveyRepository,
            IRepository<SurveyResponse> surveyResponseRepository,
            IRepository<CheckedAnswer> checkedAnswerRepository,
            IRepository<TextAnswer> textAnswerRepository,
            IQuestionService questionService,
            ITokenService tokenService)
        {
            _surveyRepository = surveyRepository;
            _surveyResponseRepository = surveyResponseRepository;
            _questionService = questionService;
            _checkedAnswerRepository = checkedAnswerRepository;
            _textAnswerRepository = textAnswerRepository;
            _tokenService = tokenService;
        }

        /// <summary>
        /// Get creator survey by Id with details including questions and answers.
        /// </summary>
        public async Task<CreatorSurveyWithDetailsWebModel> GetCreatorSurveyByIdAsync(int Id, QSurveyUser user)
        {
            var spec = new SurveyWithQuestionsAnswersSpecification(Id);

            var surveys = await _surveyRepository.ListAsync(spec);

            var survey = surveys.FirstOrDefault(s => s.AuthorId == user.Id);

            if (survey == null)
            {
                throw new NotFoundException($"Survey with Id {Id} was not found for creator {user.Id}");
            }

            var countedQuestionWebModels = new List<QuestionWithCountedAnswersWebModel>();
            var textQuestionWebModels = new List<QuestionWithTextAnswersWebModel>();

            foreach (var question in survey.Questions)
            {
                if (question.QuestionType == QuestionType.MultiChoice || question.QuestionType == QuestionType.SingleChoice)
                {
                    var answerWebModels = new List<CountedAnswerWebModel>();

                    if (question.AnswerOptions != null && question.AnswerOptions.Any())
                    {
                        foreach (var answerOption in question.AnswerOptions)
                        {
                            var webModel = new CountedAnswerWebModel
                            {
                                Id = answerOption.Id,
                                Content = answerOption.Content,
                                QuestionId = answerOption.QuestionId,
                                TimesSelected = (await _checkedAnswerRepository.ListAsync(new CheckedAnswerByAnswerOptionIdSpecification(answerOption.Id))).Count
                            };

                            answerWebModels.Add(webModel);
                        }
                    }

                    countedQuestionWebModels.Add(new QuestionWithCountedAnswersWebModel
                    {
                        Id = question.Id,
                        SurveyId = question.SurveyId,
                        Content = question.Content,
                        IsRequired = question.IsRequired,
                        Order = question.Order,
                        QuestionType = question.QuestionType.ToString(),
                        Answers = answerWebModels
                    });

                }
                else if (question.QuestionType == QuestionType.Text)
                {
                    var answers = await _textAnswerRepository.ListAsync(new TextAnswerByQuestionIdSpecification(question.Id));

                    var answerWebModels = new List<TextAnswerWebModel>();

                    foreach(var answer in answers)
                    {
                        answerWebModels.Add(new TextAnswerWebModel
                        {
                            Id = answer.Id,
                            Content = "",
                            QuestionId = answer.QuestionId,
                            AnswerContent = answer.Content
                        });
                    }

                    textQuestionWebModels.Add(new QuestionWithTextAnswersWebModel
                    {
                        Id = question.Id,
                        SurveyId = question.SurveyId,
                        Content = question.Content,
                        IsRequired = question.IsRequired,
                        Order = question.Order,
                        QuestionType = question.QuestionType.ToString(),
                        Answers = answerWebModels
                    });
                }
            }

            return new CreatorSurveyWithDetailsWebModel
            {
                Id = survey.Id,
                Title = survey.Title,
                Description = survey.Description,
                CreationDate = survey.CreationDate,
                ModificationDate = survey.ModificationDate,
                AuthorId = user.Id,
                Responses = (await _surveyResponseRepository.ListAsync(new SurveyResponseSpecification(survey.Id))).Count,
                CountedQuestions = countedQuestionWebModels,
                TextQuestions = textQuestionWebModels
            };
        }

        /// <summary>
        /// Get all surveys created by a specific user.
        /// </summary>
        public async Task<IEnumerable<CreatorSurveyWebModel>> GetCreatorSurveysAsync(QSurveyUser user)
        {
            var specification = new CreatorSurveySpecification(user.Id);
            var surveys = await _surveyRepository.ListAsync(specification);

            var surveyModels = new List<CreatorSurveyWebModel>();

            foreach (var s in surveys)
            {
                var responseCount = (await _surveyResponseRepository.ListAsync(new SurveyResponseSpecification(s.Id))).Count;

                surveyModels.Add(new CreatorSurveyWebModel
                {
                    Responses = responseCount,
                    AuthorId = user.Id,
                    Id = s.Id,
                    CreationDate = s.CreationDate,
                    Description = s.Description,
                    Title = s.Title
                });
            }

            return surveyModels;
        }

        /// <summary>
        /// Get survey by Id with questions and answers.
        /// </summary>
        public async Task<SurveyWebModel> GetSurveyByIdAsync(int Id)
        {
            var _spec = new SurveyWithQuestionsAnswersSpecification(Id);
            var survey = await _surveyRepository.FirstOrDefaultAsync(_spec);

            return survey == null ? throw new NotFoundException($"Survey with Id {Id} was not found") : survey.PrepareSurveyWebModel();
        }

        /// <summary>
        /// Get all surveys available to the public, without details.
        /// </summary>
        public async Task<IEnumerable<SurveyWebModel>> GetSurveysAsync()
        {
            var surveys = await _surveyRepository.ListAsync();

            return surveys.Select(s => s.PrepareSurveyWebModel());
        }

        /// <summary>
        /// Save a new survey along with its questions and answer options.
        /// </summary>
        public async Task<SurveyWebModel> SaveSurveyAsync(SaveSurveyRequest request, QSurveyUser user)
        {
            var survey = new Survey
            {
                AuthorId = user.Id,
                Title = request.Title,
                Description = request.Description,
                CreationDate = DateTime.UtcNow,
                ModificationDate = DateTime.UtcNow,
                Questions = []
            };

            var addedSurvey = await _surveyRepository.AddAsync(survey);

            if (addedSurvey == null)
            {
                throw new Exception("Something went wrong when adding new Survey");
            }

            var questionWebModels = new List<QuestionWebModel>();

            foreach (var item in request.Questions)
            {
                SaveQuestionRequest saveQuestionRequest = new()
                {
                    SurveyId = addedSurvey.Id,
                    AnswerOptions = item.AnswerOptions,
                    Content = item.Content,
                    QuestionType = item.QuestionType,
                    IsRequired = item.IsRequired,
                    Order = item.Order,
                };

                var questionWebModel = await _questionService.SaveQuestionAsync(saveQuestionRequest, user);
                questionWebModels.Add(questionWebModel);
            }

            var _spec = new SurveyWithQuestionsAnswersSpecification(addedSurvey.Id);
            var surveyWithQuestions = await _surveyRepository.FirstOrDefaultAsync(_spec);

            return surveyWithQuestions == null
                ? throw new NotFoundException($"Survey with Id {addedSurvey.Id} not found when preparing response.")
                : surveyWithQuestions.PrepareSurveyWebModel();
        }

        /// <summary>
        /// Submit a survey response with answers to questions.
        /// </summary>
        public async Task<IActionResult> SubmitSurvey(SubmitSurveyRequest request)
        {
            var _spec = new SurveyWithQuestionsAnswersSpecification(request.SurveyId);
            var survey = await _surveyRepository.FirstOrDefaultAsync(_spec);

            if (survey == null)
            {
                throw new NotFoundException($"Survey with Id {request.SurveyId} was not found");
            }

            var user = new QSurveyUser();

            try
            {
                user = _tokenService.GetUser();
            }
            catch (NotFoundException e)
            {
                user = null;
            }

            List<CheckedAnswer> checkedAnswers = [];
            List<TextAnswer> textAnswers = [];
            var answeredQuestionIds = new HashSet<int>();
            var requiredQuestionIds = survey.Questions.Where(q => q.IsRequired).Select(q => q.Id).ToHashSet();

            foreach (var response in request.Responses)
            {
                if (!response.TryGetValue("questionId", out var qidObj) || !int.TryParse(qidObj?.ToString(), out int questionId))
                    throw new BadRequestException("Missing or invalid questionId.");

                var question = survey.Questions.FirstOrDefault(q => q.Id == questionId);

                if (question == null)
                {
                    throw new NotFoundException($"Question with Id {questionId} was not found in the survey.");
                }

                // multi-choice answer
                if (response.TryGetValue("selectedOptionIds", out var selectedOptionsObj))
                {
                    var selectedOptions = JsonSerializer.Deserialize<List<int>>(selectedOptionsObj.ToString()!);

                    if (question.QuestionType != QuestionType.MultiChoice)
                    {
                        throw new BadRequestException($"Question with Id {questionId} is not a multi-choice, but multiple options were provided.");
                    }
                    if (question.IsRequired && !selectedOptions.Any())
                    {
                        throw new BadRequestException($"At least one option must be selected for question ID {questionId}.");
                    }

                    foreach (var optionId in selectedOptions)
                    {
                        if (!question.AnswerOptions.Any(o => o.Id == optionId))
                        {
                            throw new BadRequestException($"Selected option ID {optionId} is not valid for question ID {questionId}.");
                        }

                        checkedAnswers.Add(new CheckedAnswer
                        {
                            AnswerOptionId = optionId
                        });
                    }
                }
                // single-choice answer
                else if (response.TryGetValue("selectedOptionId", out var selectedOptionObj))
                {
                    if (question.QuestionType != QuestionType.SingleChoice)
                    {
                        throw new BadRequestException($"Question with Id {questionId} is not a single-choice, but single option was provided.");
                    }

                    if (int.TryParse(selectedOptionObj?.ToString(), out int selectedOptionId))
                    {
                        if (question.IsRequired && selectedOptionId == 0)
                        {
                            throw new BadRequestException($"An option must be selected for question ID {questionId}.");
                        }
                        if (!question.AnswerOptions.Any(o => o.Id == selectedOptionId))
                        {
                            throw new BadRequestException($"Selected option ID {selectedOptionId} is not valid for question ID {questionId}.");
                        }

                        checkedAnswers.Add(new CheckedAnswer
                        {
                            AnswerOptionId = selectedOptionId
                        });
                    }
                }
                // text answer
                else if (response.TryGetValue("answer", out var answerObj))
                {
                    if (question.QuestionType != QuestionType.Text)
                    {
                        throw new BadRequestException($"Question with Id {questionId} is not a text question, but an answer was provided.");
                    }
                    if (question.IsRequired && string.IsNullOrWhiteSpace(answerObj?.ToString()))
                    {
                        throw new BadRequestException($"Answer text is required for question ID {questionId}.");
                    }

                    textAnswers.Add(new TextAnswer
                    {
                        QuestionId = questionId,
                        Content = answerObj?.ToString() ?? string.Empty
                    });
                }
                else
                {
                    throw new BadRequestException($"Question {questionId} has no valid answer.");
                }

                answeredQuestionIds.Add(question.Id);
            }

            var missingRequired = requiredQuestionIds.Except(answeredQuestionIds).ToList();
            if (missingRequired.Any())
            {
                throw new BadRequestException($"The following required questions were not answered: {string.Join(", ", missingRequired)}");
            }

            var surveyResponse = new SurveyResponse
            {
                SurveyId = request.SurveyId,
                ResponseDate = DateTime.UtcNow,
                ResponseAuthorId = user?.Id,
            };

            await _surveyResponseRepository.AddAsync(surveyResponse);

            checkedAnswers.ForEach(a => a.SurveyResponseId = surveyResponse.Id);
            textAnswers.ForEach(a => a.SurveyResponseId = surveyResponse.Id);

            await _checkedAnswerRepository.AddRangeAsync(checkedAnswers);
            await _textAnswerRepository.AddRangeAsync(textAnswers);

            return new OkObjectResult("Survey submitted successfully.");
        }

        /// <summary>
        /// Update an existing survey's title and description.
        /// </summary>
        public async Task<SurveyWebModel> UpdateSurveyAsync(UpdateSurveyRequest request, QSurveyUser user)
        {
            var survey = await _surveyRepository.GetByIdAsync(request.Id) ?? throw new NotFoundException($"Survey with Id {request.Id} was not found");

            if (survey.AuthorId != user.Id && !user.IsAdmin())
            {
                throw new UnauthorizedAccessException("You do not have permission to update this survey.");
            }

            if (request.Title != null) survey.Title = request.Title;
            if (request.Description != null) survey.Description = request.Description;

            await _surveyRepository.UpdateAsync(survey);

            return survey.PrepareSurveyWebModel();
        }
    }
}