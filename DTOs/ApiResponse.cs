using System;
using System.Collections.Generic;
using System.Text;

namespace General.Common
{
    public class ApiResponse<T>
    {
        public bool ResponseStatus { get; set; }

        public int ResponseCode { get; set; }

        public string ResponseMessage { get; set; }

        public T ResponseData { get; set; }
    }
}
