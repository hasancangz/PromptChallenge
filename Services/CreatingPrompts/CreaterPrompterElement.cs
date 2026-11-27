using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.CreatingPrompts
{
    internal static class CreaterPrompterElement
    {

        private static Dictionary<string, ICreatePrompt> variousOfBug = new Dictionary<string, ICreatePrompt>()
        {
            { "Backend", new BackendPrompt() },
            {"ORM",new OrmPrompt() },
            {"ProgrammingLanguage",new ProgrammingLanguagePrompt() },
            {"SQL",new SqlPrompt() }
         //{ "ProgramingFundamentals", "Possible intentional bug categories: Encapsulation\r\nInheritance\r\nPolymorphism\r\nAbstraction\r\nInterfaces\r\nComposition\r\nSOLID\r\nEquality & Object Semantics\r\nCollections & LINQ\r\nGenerics\r\nExceptions\r\nImmutability & State\r\nEnums / Structs / Records\r\nBasic business logic" }
        };

        internal static ICreatePrompt ParticularPrompter(string challengecategory)
        {
            //özelleştir

            if (!variousOfBug.TryGetValue(challengecategory, out ICreatePrompt createPrompt))
                throw new Exception();

          

            return createPrompt;


        }

    }
}
