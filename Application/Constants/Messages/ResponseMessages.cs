namespace Application.Constants.Messages
{
    public static class ResponseMessages
    {
        public static string ValidationErrorsOccurred = "Validation errors have occurred.";
        public static string NotAuthenticated = "You are not authenticated.";
        public static string NotAuthorized = "You do not have permissions on this resource.";
        public static string NotValidCredentials = "User credentials are not valid.";
        public static string Created = "Successfully created.";
        public static string Updated = "Successfully updated.";
        public static string Deleted = "Successfully deleted.";
        public static string Authenticated = "Successfully authenticated.";
        public static string Confirmed = "Successfully confirmed.";
        public static string Sent = "Successfully sent.";
        public static string Reset = "Successfully reset.";
        public static string InvalidResetToken = "The reset token is invalid.";
        public static string ValidResetToken = "The reset token is valid.";
        public static string EmailAlreadyInUse(string email) => $"The email {email} is already in use.";
        public static string ClosedSession => $"The session is closed.";
        public static string NotExist(string description) => $"{description} does not exist.";
        public static string HadBeenCreated(string description) => $"{description} had already been created previously.";
        public static string IsExpired(string description) => $"{description} is expired.";
        public static string HadBeenConfirmed(string description) => $"{description} had already been confirmed previously.";
        public static string HaveNotBeenConfirmed(string description) => $"{description} have not been confirmed.";
        public static string NotFoundById(int id) => $"Row with id {id} not found.";
        public static string InvalidPut(int id, int entityId) => $"Id {id} doesn't match with the object id {entityId}.";
        public static string NotConfirmed(string description) => $"{description} couldn't be confirmed.";
        public static string ClientNotProvided(string description) => $"The Client is mandatory to the payment type {description}.";
    }
}
