using System.IO;

namespace Aruba.WebApi.Client
{
    public class FileData
    {
        /// <summary>
        /// Form Element Name.
        /// </summary>
        public string DataName { get; set; }
        /// <summary>
        /// File Name.
        /// </summary>
        public string FileName { get; set; }
        /// <summary>
        /// File Content.
        /// </summary>
        public byte[] Content { get; private set; }


        /// <summary>
        /// Initialize a new instance of the FileData class.
        /// </summary>
        /// <param name="dataName">The name of the form element.</param>
        /// <param name="filePath">The path of the file.</param>
        /// <param name="fileName">The name of the file. If null use the path.</param>
        public FileData(string dataName, string filePath, string fileName = null)
        {
            DataName = dataName;
            Content = File.ReadAllBytes(filePath);

            if (string.IsNullOrEmpty(fileName))
                FileName = Path.GetFileName(filePath);
            else
                FileName = fileName;
        }

        /// <summary>
        /// Initialize a new instance of the FileData class.
        /// </summary>
        /// <param name="dataName">The name of the form element.</param>
        /// <param name="fileContent">The content of the file.</param>
        /// <param name="fileName">The name of the file.</param>
        public FileData(string dataName, byte[] fileContent, string fileName)
        {
            DataName = dataName;
            Content = fileContent;
            FileName = fileName;
        }
    }
}
