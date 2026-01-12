using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <AttachmentsCollection>
    ///         <Items>
    ///             <Attachment>
    ///                 <Path>path/to/file</Path>
    ///             </Attachment>
    ///             <Attachment>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </AttachmentsCollection>
    /// </summary>
    public class AttachmentsCollection : XMLParametersCollectionBase<Attachment>
    {
    }

    public class Attachment
    {
        public string Path { get; set; }
    }
}
