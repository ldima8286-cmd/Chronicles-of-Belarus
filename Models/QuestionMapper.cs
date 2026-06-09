using System.Collections.Generic;
using System.Data;
using Dapper;
using BelarusChronicles.Models;

namespace BelarusChronicles.Services
{
    public class QuestionMapper
    {
        public static void Initialize()
        {
            SqlMapper.SetTypeMap(typeof(Question), new CustomPropertyTypeMap(
                typeof(Question),
                (type, columnName) =>
                {
                    if (columnName == "Options")
                    {
                        return type.GetProperty("OptionsText");
                    }
                    return type.GetProperty(columnName);
                }
            ));
        }
    }
}