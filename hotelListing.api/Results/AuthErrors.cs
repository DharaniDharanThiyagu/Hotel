namespace hotelListing.api.Results
{
    public static class AuthErrors
    {
        public static readonly Error EmailAlreadyRegistered =
            Error.Conflict(
                "EMAIL_ALREADY_REGISTERED",
                "Email is already registered.");

        public static readonly Error InvalidRegistration =
            Error.Validation(
                "INVALID_REGISTRATION",
                "Registration information is invalid.");

        public static readonly Error InvalidCredentials =
            Error.Validation(
                "INVALID_CREDENTIALS",
                "Email or password is invalid.");

        public static readonly Error UserNotFound =
            Error.NotFound(
                "USER_NOT_FOUND",
                "The requested user was not found.");

        public static readonly Error InvalidPasswordChange =
            Error.Validation(
                "INVALID_PASSWORD_CHANGE",
                "The current or new password is invalid.");

        public static readonly Error AccountLocked =
            Error.Validation(
                "ACCOUNT_LOCKED",
                "The account is temporarily locked.");
    }
}
