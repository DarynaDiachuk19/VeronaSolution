using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Options
{
    public record OptionId(Guid Value)
    {
        public static OptionId Empty() => new(Guid.Empty);
        public static OptionId New() => new(Guid.NewGuid());
        public override string ToString() => Value.ToString();
    }
}
