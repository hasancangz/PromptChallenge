using Domain.Enums;
using Services.AI.ResponseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CreatingPrompts
{
    internal class CreatingPrompt
    {


        public static string CreatingRequestPrompt(string challengecategory, string challengelevel, string challengetechnology)
        {

            ICreatePrompt createPrompt = CreaterPrompterElement.ParticularPrompter(challengecategory);


            var prompt = createPrompt.CreatingRequestPrompt(challengecategory, challengelevel, challengetechnology);

           

            return prompt;

        }
        public static string CreatingResponsePrompt(string challengecategory,CreatingQuestionResult  creatingQuestionResult,string userResponse)
        {

            ICreatePrompt createPrompt = CreaterPrompterElement.ParticularPrompter(challengecategory);

            string prompt = createPrompt.CreatingResponsePrompt(creatingQuestionResult, userResponse);

            return prompt;

        }


    }
}
