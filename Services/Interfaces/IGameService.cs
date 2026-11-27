using Persistence.QueryDTO;
using Services.AI.ResponseModels;
using Services.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.Interfaces
{
    public interface IGameService
    {

        //public Task<EvaluvatingPromptByAI> EvaluvatingPrompt(string Id,ChallengeResponse challengeResponse, CancellationToken cancellationToken);
        public Task<ChallengeState> StartedGame(string Id, GameDetails gameDetails, CancellationToken cancellationToken);

    }
}
