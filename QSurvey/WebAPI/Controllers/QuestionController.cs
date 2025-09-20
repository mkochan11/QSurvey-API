using ApplicationCore.Entities;
using ApplicationCore.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ApplicationCore.Requests.Question;
using ApplicationCore.WebModels.Question;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionController : ControllerBase
    {
        private readonly ITokenService _tokenService;
        private readonly IQuestionService _questionService;

        public QuestionController(
            ITokenService tokenService, 
            IQuestionService questionService)
        {
            _tokenService = tokenService;
            _questionService = questionService;
        }

        [HttpPost("")]
        [Authorize(Roles = "Creator, Administrator")]
        [ProducesResponseType<QuestionWebModel>(StatusCodes.Status200OK)]
        public async Task<IActionResult> SaveQuestion([FromBody] SaveQuestionRequest request)
        {
            QSurveyUser user = _tokenService.GetUser();
            return Ok(await _questionService.SaveQuestionAsync(request, user));
        }
    }
}
