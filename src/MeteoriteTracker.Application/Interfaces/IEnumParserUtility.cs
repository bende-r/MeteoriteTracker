using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MeteoriteTracker.Application.Interfaces
{
    public interface IEnumParserUtility
    {
        TEnum Parse<TEnum>(string? value) where TEnum : struct, Enum;
    }
}
