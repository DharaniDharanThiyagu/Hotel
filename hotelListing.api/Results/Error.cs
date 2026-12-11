
namespace hotelListing.api.Results
{
    public readonly record struct Error(string Code, string Description)
    {
        public static readonly Error None = new("", "");

        public bool IsNone => string.IsNullOrWhiteSpace(Code);

        // Common error factory methods
        public static Error NotFound(string code, string description)
            => new(code, description);

        public static Error Validation(string code, string description)
            => new(code, description);

        public static Error Conflict(string code, string description)
            => new(code, description);
    }
}
