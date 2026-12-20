using System.IO;
using MediaStorage;

namespace NzbDrone.Core.MediaFiles
{
    internal sealed class ObjectTagFile : TagLib.File.IFileAbstraction
    {
        public ObjectTagFile(string name)
        {
            Name = name;
        }

        public string Name { get; }
        public Stream ReadStream => MediaStore.Open(Name);
        public Stream WriteStream => MediaStore.Open(Name, FileMode.OpenOrCreate);

        public void CloseStream(Stream stream)
        {
            stream.Dispose();
        }
    }
}
