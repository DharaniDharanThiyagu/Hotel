
namespace hotelListing.api.Results
{
    public readonly record struct Result<T>
    {
        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;

        public T? Value { get; }
        public Error[] Errors { get; }

        private Result(bool isSuccess, T? value, Error[] errors)
        {
            IsSuccess = isSuccess;
            Value = value;
            Errors = errors;
        }

        // Success
        public static Result<T> Success(T value)
        {
            ArgumentNullException.ThrowIfNull(value);

            return new Result<T>(
                true,
                value,
                Array.Empty<Error>());
        }

        // Failure
        public static Result<T> Failure(params Error[] errors)
        {
            ArgumentNullException.ThrowIfNull(errors);

            if (errors.Length == 0)
                throw new ArgumentException(
                    "At least one error is required.",
                    nameof(errors));

            if (errors.Any(error => error.IsNone))
                throw new ArgumentException(
                    "Failure cannot contain Error.None.",
                    nameof(errors));

            return new Result<T>(
                false,
                default,
                errors.ToArray());
        }

        // Bad request
        public static Result<T> BadRequest(params Error[] errors)
            => Failure(errors);

        // Not found
        public static Result<T> NotFound(Error error)
            => Failure(error);

        // Map: T -> K
        public Result<K> Map<K>(Func<T, K> map)
        {
            ArgumentNullException.ThrowIfNull(map);

            return IsSuccess
                ? Result<K>.Success(map(Value!))
                : Result<K>.Failure(Errors);
        }

        // Bind: T -> Result<K>
        public Result<K> Bind<K>(Func<T, Result<K>> bind)
        {
            ArgumentNullException.ThrowIfNull(bind);

            return IsSuccess
                ? bind(Value!)
                : Result<K>.Failure(Errors);
        }

        // Ensure: Validate the current value
        public Result<T> Ensure(
            Func<T, bool> predicate,
            Error error)
        {
            ArgumentNullException.ThrowIfNull(predicate);

            if (IsFailure)
                return this;

            return predicate(Value!)
                ? this
                : Failure(error);
        }

        // Match: Handle success or failure
        public K Match<K>(
            Func<T, K> onSuccess,
            Func<Error[], K> onFailure)
        {
            ArgumentNullException.ThrowIfNull(onSuccess);
            ArgumentNullException.ThrowIfNull(onFailure);

            return IsSuccess
                ? onSuccess(Value!)
                : onFailure(Errors);
        }
    }
}
