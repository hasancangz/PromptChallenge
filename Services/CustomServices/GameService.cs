using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Persistence;
using Persistence.Interfaces;
using Persistence.QueryDTO;
using Persistence.Repository;
using Services.AI;
using Services.AI.ResponseModels;
using Services.CreatingPrompts;
using Services.DTO;
using Services.Exceptions;
using Services.Factory;
using Services.Helpers;
using Services.Interfaces;
using System.Data;
using System.Text.Json;


namespace Services.CustomServices
{

    public class GameService : IGameService
    {
        private readonly ILogger _logger;
        private IMemoryCache memoryCache;
        private IMapper _mapper;
        private IEvaluvatedPromptRepository evaluvatedRepository;
        private UserRepository _userRepository;
        private IAIClient _AIClient;

        public GameService(ILogger<GameService> logger, IMapper mapper, UserRepository userManager, IAIClient aIClient, IMemoryCache memoryCache,IEvaluvatedPromptRepository evaluvatedPromptRepository)
        {
            this._mapper = mapper;
            this._logger = logger;
            this._userRepository = userManager;
            this._AIClient = aIClient;
            this.evaluvatedRepository = evaluvatedPromptRepository;
            this.memoryCache = memoryCache;
        }


        public async Task<ChallengeState> StartedGame(string Id, GameDetails gameDetails, CancellationToken cancellationToken)
        {

            string prompt = await Prompt(Id, gameDetails);


            CreatingQuestionResult AIresponse = await SendingPrompt<CreatingQuestionResult>(prompt, cancellationToken);


            ChallengeState challengeState = CreatingChallengeState(gameDetails, AIresponse);



            memoryCache.Set($"question_{Id}", challengeState, challengeState.ExpiredAt.AddMinutes(60));

            return challengeState;


        }

        public async Task<EvaluvatingPromptByAI> EvaluvatingPrompt(string Id, ChallengeResponse challengeResponse, CancellationToken cancellationToken)
        {



            if (!memoryCache.TryGetValue<ChallengeState>($"question_{Id}", out ChallengeState challengeState))
                throw new NotFoundInCache("You are failed !! You didnt answer the question in time");


            //response backend özel mi değil mi ??
            string promptResponse = CreatingPrompt.CreatingResponsePrompt(challengeState.ChallengeCategory.ToString(),challengeState.Question, challengeResponse.ClientResponse);


            EvaluvatingPromptByAI AIresponse = await SendingPrompt<EvaluvatingPromptByAI>(promptResponse, cancellationToken);


            EvaluvatingPromptByAI evaluvatingPromptByAI = AIresponse.WithLevel(challengeState.ChallengeLevel);


            var evaluvatedPrompt = CreatingEvaluvatedPrompt(Id, evaluvatingPromptByAI, challengeState);




            await evaluvatedRepository.Add(evaluvatedPrompt);

            await evaluvatedRepository.SaveChanges();




            return evaluvatingPromptByAI;



        }

        private ChallengeState CreatingChallengeState(GameDetails gameDetails, CreatingQuestionResult AIresponse)
        {

            DateTime expiredtime = AssignTime.CreatingTimeState(gameDetails.ChallengeLevel);


            ChallengeState challengeState = new ChallengeState(DateTime.UtcNow, expiredtime, gameDetails.ChallengeLevel, AIresponse, gameDetails.ChallengeCategory);

            return challengeState;

        }

        private EvaluvatedPrompt CreatingEvaluvatedPrompt(string Id, EvaluvatingPromptByAI evaluvatingPromptByAI, ChallengeState challengeState)
        {


            return new EvaluvatingPromptBuilder().WithStartedTime(challengeState.StartedAt).WithFinishedTime(DateTime.Now).WithChallengeCategory(challengeState.ChallengeCategory).WithChallengeLevel(challengeState.ChallengeLevel).WithScore(evaluvatingPromptByAI.CurrentScore).WithUserId(Id).Build();


        }

        private async Task<string> Prompt(string Id, GameDetails gameDetails)
        {



            IDetails details = await DetailsFactory.CreateDetails(Id, gameDetails.ChallengeCategory, gameDetails.ChallengeLevel, _userRepository);

            string prompt = CreatingPrompt.CreatingRequestPrompt(details.ChallengeCategory, details.ChallengeLevel, details.ChallengeTechnology);

            return prompt;
        }

        private async Task<T> SendingPrompt<T>(string prompt, CancellationToken cancellationToken)
        {

            return await _AIClient.GenerateContentAsync<T>(prompt, cancellationToken);

        }


    }

}
