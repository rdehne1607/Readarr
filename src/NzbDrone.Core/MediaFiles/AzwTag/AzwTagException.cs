using System;

namespace NzbDrone.Core.MediaFiles.Azw
{
    [Serializable]
    public class AzwTagException : Exception
    {
        public AzwTagException(string message)
            : base(message)
        {
        }

        [System.Obsolete("Formatter-based serialization is obsolete.")]
        protected AzwTagException(System.Runtime.Serialization.SerializationInfo info,
            System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }
    }
}
