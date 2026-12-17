using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ecommerce.Application.Common
{
    public class Result
    {

        public Result( bool IsSuccess, IReadOnlyList<Error> errors)
        {
            this.IsSuccess = IsSuccess;
            Errors = errors;
        }

        public bool IsSuccess { get; set; }

        public IReadOnlyList<Error> Errors { get;}


        public static Result OK()=> new Result(IsSuccess: true,Array.Empty<Error>());
        public static Result Fail(Error error)=> new Result (IsSuccess: false, new[] {error});
        public static Result Fail(IReadOnlyList<  Error> errors) => new Result(IsSuccess: false, errors );
    }
    public class Result<TValue> : Result
    {
        private readonly TValue _value;

        public TValue data => IsSuccess ? _value : throw new InvalidOperationException(message: "Can Not Access Value");

        private Result(TValue value) : base(IsSuccess: true, Array.Empty<Error>())
        {
            _value = value;
        }

        private Result(Error error) : base(IsSuccess: false, new[] { error })
        {
            _value = default!;
        }
        public static Result<TValue> Ok(TValue value) => new Result<TValue>(value);

        public static Result<TValue> Fail(Error error) => new Result<TValue>(error);
    }

}
