using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Persistence.FiltersDTO;
using Persistence.Repository;
using Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Presentaion.Controller
{

    [ApiController]
    [Route("[controller]")]
    public class GameHistoryController:ControllerBase
    {

        private readonly IGameHistory gameHistory;

        public GameHistoryController(IGameHistory gameHistory)
        {
            this.gameHistory = gameHistory;
        }


        [OutputCache(PolicyName ="LeaderBoard")]
        [HttpGet]
        public async Task<IActionResult> LeaderBoard([FromQuery] BaseQuery baseQuery)
        {



            var leaderboard = await gameHistory.LeaderBoard(baseQuery);


           return Ok(leaderboard);

      


        }


        [HttpGet("previouschallenge/{Id}")]
        
        public async Task<IActionResult> PreviousevaluatedPrompt([FromRoute]string Id,[FromQuery] evaluatedPromptQuery evaluatedPromptQuery)
        {


            var previousprompt = await gameHistory.PreviousevaluatedPrompt(Id,evaluatedPromptQuery);

            return Ok(previousprompt);

        }

    }
}
