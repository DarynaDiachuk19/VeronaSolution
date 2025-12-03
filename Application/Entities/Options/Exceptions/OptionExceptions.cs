using Domain.Options;
using LanguageExt.ClassInstances;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Entities.Options.Exceptions
{
    public abstract class OptionException(OptionId optionId, string message, Exception? innerException = null)
    : Exception(message, innerException)
    {
        public OptionId OptionId { get; } = optionId;
    }

    public class OptionAlreadyExistException(OptionId optionId) : OptionException(optionId, $"Option already exists under id {optionId}");

    public class OptionNotFoundException(OptionId optionId) : OptionException(optionId, $"Option not found under id {optionId}");

    public class UnhandledOptionException(OptionId optionId, Exception? innerException = null)
        : OptionException(optionId, "Unexpected error occurred", innerException);
}
