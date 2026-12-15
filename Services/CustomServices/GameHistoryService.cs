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

        private IevaluatedPromptRepository evaluatedRepository;

        public GameHistoryService(UserRepository userRepository,IMapper mapper,IevaluatedPromptRepository evaluatedPromptRepository)
        {
            this.userRepository = userRepository;
            this.mapper = mapper;
            this.evaluatedRepository = evaluatedPromptRepository;
        }

        public async Task<PagedList<DtoForLeaderBoard>>LeaderBoard(BaseQuery baseQuery)
        {



            var leaderboard = await userRepository.GetUserForLeaderBoard(baseQuery);

            var ToMapPagedList = PagedList<DtoForLeaderBoard>.MapToPagedList(leaderboard, baseQuery);

            if (ToMapPagedList.Count == 0)
                    throw new LeaderboardException("Leaderboard is empty currently");

            return ToMapPagedList;
        }

        public async Task<PagedList<evaluatedPromptDto>> PreviousevaluatedPrompt(string Id,evaluatedPromptQuery evaluatedPromptQuery)
        {

            //kod tekrarı

            var previousprompt = await evaluatedRepository.PreviousChallenge(Id,evaluatedPromptQuery);

            var ToMap = mapper.Map<IEnumerable<evaluatedPromptDto>>(previousprompt);

            var ToMapPagedList = PagedList<evaluatedPromptDto>.MapToPagedList(ToMap, evaluatedPromptQuery);

            if (ToMapPagedList.Count == 0)
                throw new NotFoundevaluatedPrompt("There doesnt exists any evaluated prompt yet");

            return ToMapPagedList;

        }

  

    }
}
