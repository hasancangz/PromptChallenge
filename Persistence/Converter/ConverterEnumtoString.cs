using Domain.Entities;
using Domain.TechnologiesEnums;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Text;

namespace Persistence.Converter
{
    public class ConverterEnumtoString<TEnum>:ValueConverter<TEnum,string> where TEnum : Enum
    {

        public ConverterEnumtoString():base(x=>x.ToString(),str=>(TEnum)Enum.Parse(typeof(TEnum),str))
        {
        }

     
    }
}
