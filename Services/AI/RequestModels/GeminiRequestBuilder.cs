using Mscc.GenerativeAI.Types;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.AI.RequestModels
{
    internal sealed class GeminiRequestFactory
    {
        public static GeminiRequest CreateRequest(string prompt)
        {
            return new GeminiRequest()
            {

                Contents = new GeminiContent[]
                {

                  new GeminiContent()
                  {

                    Parts = new GeminiPart[]
                    {
                        new GeminiPart
                        {
                            Text = prompt
                        }
                    }
                  }
                }

            };
        }
    }
}
