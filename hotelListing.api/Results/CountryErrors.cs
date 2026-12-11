
namespace hotelListing.api.Results
{
    public static class CountryErrors
    {
        public static readonly Error CountryNotFound =
            Error.NotFound(
                "COUNTRY_NOT_FOUND",
                "The requested country was not found.");

        public static readonly Error InvalidCountryName =
            Error.Validation(
                "INVALID_COUNTRY_NAME",
                "Country name is required.");

        public static readonly Error InvalidCountryId =
            Error.Validation(
                "INVALID_COUNTRY_ID",
                "Country ID must be greater than zero.");

        public static readonly Error CountryAlreadyExists =
            Error.Conflict(
                "COUNTRY_ALREADY_EXISTS",
                "A country with this name already exists.");
    }
}
