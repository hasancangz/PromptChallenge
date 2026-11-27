using AutoMapper;
using Persistence.FiltersDTO;
using Persistence.Repository;
using Persistence;
using Services.DTO;
using Services.Interfaces;
using Services.Exceptions;
using Domain.Dto;
using Persistence.Interfaces;

namespace Services.CustomServices
{
    public class GameHistoryService:IGameHistory
    {

        private UserRepository userRepository;

        private IMapper mapper;

        private IEvaluvatedPromptRepository evaluvatedRepository;

        public GameHistoryService(UserRepository userRepository,IMapper mapper,IEvaluvatedPromptRepository evaluvatedPromptRepository)
        {
            this.userRepository = userRepository;
            this.mapper = mapper;
            this.evaluvatedRepository = evaluvatedPromptRepository;
        }

        public async Task<PagedList<DtoForLeaderBoard>>LeaderBoard(BaseQuery baseQuery)
        {



            var leaderboard = await userRepository.GetUserForLeaderBoard(baseQuery);

            var ToMapPagedList = PagedList<DtoForLeaderBoard>.MapToPagedList(leaderboard, baseQuery);

            if (ToMapPagedList.Count == 0)
                    throw new LeaderboardException("Leaderboard is empty currently");

            return ToMapPagedList;
        }

        public async Task<PagedList<EvaluvatedPromptDto>> PreviousEvaluvatedPrompt(string Id,EvaluvatedPromptQuery evaluvatedPromptQuery)
        {

            //kod tekrarı

            var previousprompt = await evaluvatedRepository.PreviousChallenge(Id,evaluvatedPromptQuery);

            var ToMap = mapper.Map<IEnumerable<EvaluvatedPromptDto>>(previousprompt);

            var ToMapPagedList = PagedList<EvaluvatedPromptDto>.MapToPagedList(ToMap, evaluvatedPromptQuery);

            if (ToMapPagedList.Count == 0)
                throw new NotFoundEvaluvatedPrompt("There doesnt exists any evaluvated prompt yet");

            return ToMapPagedList;

        }

  

    }
}
