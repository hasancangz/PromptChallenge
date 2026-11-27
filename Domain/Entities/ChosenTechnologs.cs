using Domain.TechnologiesEnums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class ChosenTechnologs
    {


        public ORMTechnologies ORMTechnology { get; set; }

        public SqlTechnologies SQLTechnology { get; set; }

        public BackendFramework BackendTechonolgy { get; set; }

        public ProgrammingLanguages ProgramingTechnology { get; set; }




    }
}
