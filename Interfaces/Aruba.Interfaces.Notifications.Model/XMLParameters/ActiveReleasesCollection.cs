using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RM = Aruba.Business.Notifications.Model.ReadModel;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <ActiveReleasesCollection>
    ///         <Items>
    ///             <ActiveRelease>
    ///                 <ReleaseName>NewArchCart_Connectivity</ReleaseName>
    ///                 <CreatedBy>admin-infrastructure@aruba.it</CreatedBy>
    ///             </ActiveRelease>
    ///             <ActiveRelease>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </ActiveReleasesCollection>
    /// </summary>
    public class ActiveReleasesCollection : XMLParametersCollectionBase<ActiveRelease>
    {
        public List<RM.ActiveRelease> ToListOfReadModelActiveReleases()
        {
            return Items == null ? new List<RM.ActiveRelease>() :
                Items.Select(i => new RM.ActiveRelease
                {
                    CreatedBy = i.CreatedBy,
                    ReleaseName = i.ReleaseName
                }).ToList();
        }
    }

    public class ActiveRelease
    {
        public string ReleaseName { get; set; }
        public string CreatedBy { get; set; }
    }
}
