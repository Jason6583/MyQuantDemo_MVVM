using System;
using System.Runtime.Serialization;
namespace MyQuantDemo.Controls
{
    [Serializable]
    public class CryptoHedgerException : Exception
    {
        public CryptoHedgerException()
        {
        }
        public CryptoHedgerException(string message)
            : base(message)
        {
        }
        public CryptoHedgerException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
        protected CryptoHedgerException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}