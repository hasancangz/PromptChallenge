using Microsoft.AspNetCore.Mvc;
using Persistence.QueryDTO;
using System.Collections;
using Services.DTO;
using Presentaion.Filters;
using Services.Interfaces;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace Presentaion.Controller
{

    [ApiController]
    [Route("[controller]")]
    public class GameController : ControllerBase
    {

        private IGameService gameService;

        public GameController(IGameService _gameService)
        {
            this.gameService = _gameService;

        }




        [HttpPost("Start")]

        [Authorize]
        public async Task<IActionResult> StartGame([FromBody] GameDetails gameDetails, CancellationToken cancellationToken)
        {

            if (HttpContext.User == null)
                    return Unauthorized();

            var IdClaim = HttpContext.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);


            var challengestate = await gameService.StartedGame(
            IdClaim.Value, gameDetails, cancellationToken);

            return Ok(challengestate);

        }

        [HttpPost("Evaluvate")]
        [ServiceFilter(typeof(QuestionCacheFilter))]
        [Authorize]

        public async Task<IActionResult> EvaluvatePrompt([FromBody] ChallengeResponse challengeResponse, CancellationToken cancellationToken)
        {


            if (HttpContext.User == null)
                return Unauthorized();


            var IdClaim = HttpContext.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier);

            var EvaluvatedPrompt = await gameService.EvaluvatingPrompt(IdClaim.Value, challengeResponse, cancellationToken);


            return Ok(EvaluvatedPrompt);

        }


    }
}