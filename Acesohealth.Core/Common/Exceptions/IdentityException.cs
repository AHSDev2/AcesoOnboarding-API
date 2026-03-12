using System.Runtime.Serialization;

namespace Acesohealth.Core.Common.Exceptions
{
    /// <summary>
    /// Exception type for business exceptions
    /// </summary>
    [Serializable]
    public sealed class IdentityException : Exception
    {
        public IdentityException()
        {
        }

        public IdentityException(string message)
            : base(message)
        {
        }

        public IdentityException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        private IdentityException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
