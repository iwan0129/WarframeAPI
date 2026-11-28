using System;

namespace WarframeAPI
{
    public class WarframeApiException : Exception
    {
        public WarframeApiException() : base() { }

        public WarframeApiException(string message) : base(message) { }

        public WarframeApiException(string message, Exception innerException) : base(message, innerException) { }
    }
}