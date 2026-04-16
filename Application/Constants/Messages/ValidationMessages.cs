namespace Application.Constants.Messages
{
    public static class ValidationMessages
    {
        public const string NotEmpty = "{PropertyName} can't be empty.";
        public const string MaximumLength = "{PropertyName} must have {MaxLength} or less characters.";
        public const string MinimumLength = "{PropertyName} must have {MinLength} or more characters.";
        public const string NotHaveDigit = "{PropertyName} must have at leeast one number.";
        public const string NotHaveLowercaseCharacter = "{PropertyName} must have at leeast one lowercase letter.";
        public const string NotHaveUppercaseCharacter = "{PropertyName} must have at leeast one uppercase letter.";
        public const string NotHaveNonAlphanumericCharacter = "{PropertyName} must have at leeast one non-alphanumeric character.";
        public const string HaveUnsupportedCharacters = "{PropertyName} have unsupported characters.";
        public const string EmailAddress = "{PropertyName} must be a valid email.";
        public const string EqualPassword = "{PropertyName} must be equal to Password.";
    }
}
