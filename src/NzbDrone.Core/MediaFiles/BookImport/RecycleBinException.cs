using System;
using System.IO;
using System.Runtime.Serialization;

namespace NzbDrone.Core.MediaFiles.BookImport
{
    public class RecycleBinException : DirectoryNotFoundException
    {
        public RecycleBinException()
        {
        }

        public RecycleBinException(string message)
            : base(message)
        {
        }

        public RecycleBinException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        [System.Obsolete("Formatter-based serialization is obsolete.")]
        protected RecycleBinException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
