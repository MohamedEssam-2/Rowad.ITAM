using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Shared
{
    public class ResultT<T> :Result
    {
        public T Data { get; set; }
        public ResultT(bool isSuccess, T? data = default, ErrorType errorType = ErrorType.None, string errorMessage = "") : base(isSuccess, errorType, errorMessage)
        {
            Data = data;
        }
    }
}
