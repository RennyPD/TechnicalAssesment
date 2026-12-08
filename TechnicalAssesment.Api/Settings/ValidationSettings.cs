namespace TechnicalAssesment.Api.Settings
{
    public class ValidationSettings
    {
        public string EmailPattern { get; set; } = string.Empty;
        public string UppercasePattern { get; set; } = string.Empty;
        public string LowercasePattern { get; set; } = string.Empty;
        public string SpecialCharacterPattern { get; set; } = string.Empty;
        public int MinimumPasswordLength { get; set; }
    }
}
