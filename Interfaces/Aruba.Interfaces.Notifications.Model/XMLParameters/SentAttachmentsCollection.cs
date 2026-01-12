using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <SentAttachmentsCollection>
    ///         <Items>
    ///             <SentAttachment>
    ///                 <SentAttachmentType>enum value</SentAttachmentType>
    ///                 <Path>path/to/file</Path>
    ///                 <FileName>file name</FileName>
    ///             </SentAttachment>
    ///             <SentAttachment>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </SentAttachmentsCollection>
    /// </summary>
    public class SentAttachmentsCollection : XMLParametersCollectionBase<SentAttachment>
    {
    }

    public class SentAttachment
    {
        public int SentAttachmentType { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
    }
}
