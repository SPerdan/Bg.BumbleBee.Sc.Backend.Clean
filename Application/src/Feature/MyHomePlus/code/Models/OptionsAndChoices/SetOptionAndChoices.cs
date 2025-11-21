using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.MyHomePlus.Models.OptionsAndChoices
{
    [ExcludeFromCodeCoverage]
    public class SetOptionAndChoices
    {
        public int CategorySetId { get; set; }
        public int StyleSetId { get; set; }
        public int StyleId { get; set; }
        public int CategoryId { get; set; }
        public int OptionId { get; set; }
        public int SendConfirmationEmail { get; set; }
    }
}