using System;
using System.IO;
using System.IO.Abstractions;
using System.Reflection;
using MediaStorage;

namespace NzbDrone.Common.Disk
{
    // System.IO.Abstractions exposes different metadata interfaces by version.
    public class ObjectInfo : DispatchProxy
    {
        private string _path;

        internal static T For<T>(string path)
            where T : class
        {
            var info = Create<T, ObjectInfo>();
            ((ObjectInfo)(object)info)._path = path;
            return info;
        }

        protected override object Invoke(MethodInfo method, object[] args)
        {
            return method.Name switch
            {
                "get_FullName" or "ToString" => _path,
                "get_Name" => Path.GetFileName(_path),
                "get_Extension" => Path.GetExtension(_path),
                "get_DirectoryName" => Path.GetDirectoryName(_path),
                "get_Directory" or "get_Parent" => For<IDirectoryInfo>(Path.GetDirectoryName(_path)),
                "get_Exists" => MediaStore.Exists(_path, this is IDirectoryInfo),
                "get_Length" => MediaStore.Info(_path).Size,
                "get_IsReadOnly" => !MediaStore.Info(_path).Writable,
                "get_Attributes" => MediaStore.Info(_path).Folder ? FileAttributes.Directory : FileAttributes.Normal,
                "get_CreationTimeUtc" or "get_LastWriteTimeUtc" or "get_LastAccessTimeUtc" => MediaStore.Info(_path).Modified,
                "get_CreationTime" or "get_LastWriteTime" or "get_LastAccessTime" => MediaStore.Info(_path).Modified.ToLocalTime(),
                "Refresh" or "get_LinkTarget" => null,
                _ => throw new NotSupportedException(method.Name)
            };
        }
    }
}
