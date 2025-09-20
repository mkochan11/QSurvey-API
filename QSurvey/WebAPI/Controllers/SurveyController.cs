using ApplicationCore.Entities;
using ApplicationCore.Requests.Survey;
using ApplicationCore.Services.Interfaces;
using ApplicationCore.WebModels.Survey;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SurveyController : ControllerBase
    {
        private readonly ISurveyService _surveyService;
        private readonly ITokenService _tokenService;
        public SurveyController(
            ISurveyService surveyService,
            ITokenService tokenService)
        {
            _surveyService = surveyService;
            _tokenService = tokenService;
        }

        [HttpGet("/{id}")]
        [ProducesResponseType<SurveyWebModel>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSurveyById([FromRoute] int id)
        {
            var survey = await _surveyService.GetSurveyByIdAsync(id);
            return Ok(survey);
        }

        [HttpGet("/creator/{id}")]
        [ProducesResponseType<CreatorSurveyWithDetailsWebModel>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCreatorSurveyById([FromRoute] int id)
        {
            var user = _tokenService.GetUser();
            return Ok(await _surveyService.GetCreatorSurveyByIdAsync(id, user));
        }

        [HttpGet("/creator")]
        [Authorize(Roles = "Creator, Administrator")]
        [ProducesResponseType<IEnumerable<CreatorSurveyWebModel>>(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetCreatorSurveys()
        {
            var user = _tokenService.GetUser();
            var surveys = await _surveyService.GetCreatorSurveysAsync(user);
            return Ok(surveys);
        }

        [HttpPost("")]
        [Authorize(Roles = "Creator, Administrator")]
        [ProducesResponseType<SurveyWebModel>(StatusCodes.Status200OK)]
        public async Task<IActionResult> SaveSurvey([FromBody] SaveSurveyRequest request)
        {
            QSurveyUser user = _tokenService.GetUser();
            return Ok(await _surveyService.SaveSurveyAsync(request, user));
        }

        [HttpPut("")]
        [Authorize(Roles = "Creator, Administrator")]
        [ProducesResponseType<SurveyWebModel>(StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateSurvey([FromBody] UpdateSurveyRequest request)
        {
            QSurveyUser user = _tokenService.GetUser();
            return Ok(await _surveyService.UpdateSurveyAsync(request, user));
        }

        [HttpPost("/submit")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> SubmitSurvey([FromBody] SubmitSurveyRequest request)
        {
            return await _surveyService.SubmitSurvey(request);
        }
    }
}