using System;

namespace eticaretsitesi.Infrastructure.Exceptions
{
    public class BusinessException : Exception
    {
        public BusinessException(string message) : base(message)
        {
        }
    }
}
