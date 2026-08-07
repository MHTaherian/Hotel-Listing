namespace HotelListing.Results;

public class Results
{
    public readonly record struct Result
    {
        public bool IsSuccess { get; init; }
        public Error[] Errors { get; init; }
        
        private Result(bool isSuccess, Error[] errors)
            => (IsSuccess, Errors) = (isSuccess, errors);
        
        public static Result Success() => new(true, []);
        public static Result Failure(params Error[] errors) => new(false, errors);
        
        public static Result Combine(Result[] results)
        => results.Any(r => !r.IsSuccess)
        ? Failure(results.Where(r => r.IsSuccess).SelectMany(r => r.Errors).ToArray())
        : Success();
    }  
    public readonly record struct Result<T>
    {
        public bool IsSuccess { get; init; }
        public T? Value { get; init; }
        public Error[] Errors { get; init; }
        
        private Result(bool isSuccess, T? value, Error[] errors)
            => (IsSuccess, Value, Errors) = (isSuccess, value, errors);
        
        public static Result<T> Success(T value) => new(true, value, []);
        public static Result<T> Failure(params Error[] errors) => new(false,default, errors);
        
        public Result<K> Map<K>(Func<T, K> map)
        => IsSuccess ? Result<K>.Success(map(Value!)) : Result<K>.Failure(Errors);
        
        public Result<K> Bind<K>(Func<T, Result<K>> next)
        => IsSuccess ? next(Value!) : Result<K>.Failure(Errors);
        
        public Result<T> Ensure(Func<T, bool> predicate, Error error)
        => IsSuccess && !predicate(Value!) ? Failure(error) : this;
    }
    public readonly record struct Error(string Code, string Description)
    {
        public static readonly Error None = new("", "");
        public bool IsNone => string.IsNullOrEmpty(Code);
    }
}