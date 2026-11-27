using Services.AI.ResponseModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CreatingPrompts
{
    public interface ICreatePrompt
    {

       public string CreatingRequestPrompt(string challengecategory, string challengelevel, string challengetechnology);
        public string CreatingResponsePrompt(CreatingQuestionResult creatingQuestionResult, string UserResponse);

    }
}
