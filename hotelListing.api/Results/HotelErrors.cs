namespace hotelListing.api.Results
{
    public static class HotelErrors
    {
        public static readonly Error HotelNotFound =
            Error.NotFound(
                "HOTEL_NOT_FOUND",
                "The requested hotel was not found.");

        public static readonly Error InvalidHotelId =
            Error.Validation(
                "INVALID_HOTEL_ID",
                "Hotel ID must be greater than zero.");

        public static readonly Error InvalidHotelData =
            Error.Validation(
                "INVALID_HOTEL_DATA",
                "Hotel name and address are required.");

        public static readonly Error InvalidCountryId =
            Error.Validation(
                "INVALID_COUNTRY_ID",
                "The requested country was not found.");
    }
}
