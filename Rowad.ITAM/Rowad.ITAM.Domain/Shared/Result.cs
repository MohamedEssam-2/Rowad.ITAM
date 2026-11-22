using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Shared
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public ErrorType ErrorType { get; set; }
        public string? ErrorMessage { get; set; }

        protected Result(bool isSuccess, ErrorType errorType, string? errorMessage)
        {
            IsSuccess = isSuccess;
            ErrorType = errorType;
            ErrorMessage = errorMessage;
        }
        public static Result Success()
        {
            return new Result(true, ErrorType.None, null);
        }
        public static Result Failure(string errorMessage, ErrorType errorType = ErrorType.Failure)
        {
            return new Result(false, errorType, errorMessage);
        }
    }
}
