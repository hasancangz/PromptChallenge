using Microsoft.AspNetCore.Mvc;
using Persistence.QueryDTO;
using System.Collections;
using Services.DTO;
using Presentaion.Filters;
using Services.Interfaces;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Net.Http.Headers;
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



        [EnableRateLimiting("login")]

        [HttpPost("{Id}")]
        public async Task<IActionResult> StartGame([FromRoute] string Id, [FromBody] GameDetails gameDetails, CancellationToken cancellationToken)
        {

            HttpContext.Items.TryGetValue("User_Id", out object value);

       

            var challengestate = await gameService.StartedGame((string)value, gameDetails, cancellationToken);
            //var challengestate = await gameService.StartedGame(Id, gameDetails, cancellationToken);


            return Ok(challengestate);

        }

        //        [HttpPost]
        //        [ServiceFilter(typeof(QuestionCacheFilter))]
        //        public async Task<IActionResult> EvaluvatePrompt([FromBody] ChallengeResponse challengeResponse, CancellationToken cancellationToken)
        //        {

        //            HttpContext.Items.TryGetValue("User_Id", out object value);

        //            var EvaluvatedPrompt = await gameService.EvaluvatingPrompt((string)value, challengeResponse, cancellationToken);


        //            return Ok(EvaluvatedPrompt);

        //        }


    }
}