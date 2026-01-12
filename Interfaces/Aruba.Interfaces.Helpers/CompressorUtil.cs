using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Helpers
{
    public class CompressorUtil
    {
        public static void CompressFile(string sourceFileNamePath, string destinationPath, string compressedExtension)
        {
            var fileToCompress = new FileInfo(sourceFileNamePath);
            using (FileStream originalFileStream = fileToCompress.OpenRead())
            {
                if ((File.GetAttributes(fileToCompress.FullName) &
                    FileAttributes.Hidden) != FileAttributes.Hidden & fileToCompress.Extension != compressedExtension)
                {
                    using (FileStream compressedFileStream = File.Create(fileToCompress.FullName + compressedExtension))
                    {
                        using (GZipStream compressionStream = new GZipStream(compressedFileStream,
                            CompressionMode.Compress))
                        {
                            originalFileStream.CopyTo(compressionStream);
                        }
                    }
                    FileInfo info = new FileInfo(Path.Combine(destinationPath, Path.GetFileName(sourceFileNamePath)) + compressedExtension);                                        
                }
            }            
        }

        public static void DecompressFile(string sourceFileNamePath, string destinationPath)
        {
            var fileToDecompress = new FileInfo(sourceFileNamePath);
            using (FileStream originalFileStream = fileToDecompress.OpenRead())
            {
                string currentFileName = fileToDecompress.FullName;
                string newFileName = Path.Combine(destinationPath, Path.GetFileNameWithoutExtension(currentFileName));

                using (FileStream decompressedFileStream = File.Create(newFileName))
                {
                    using (GZipStream decompressionStream = new GZipStream(originalFileStream, CompressionMode.Decompress))
                    {
                        decompressionStream.CopyTo(decompressedFileStream);                        
                    }
                }
            }
        }
    }
}
