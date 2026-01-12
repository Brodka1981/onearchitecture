using Aruba.Interfaces.Notifications.Model.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aruba.Interfaces.Notifications.Model.XMLParameters
{
    /// <summary>
    /// Serialized like:
    ///     <UsedSnippetsCollection>
    ///         <Items>
    ///             <UsedSnippet>
    ///                 <SnippetName>PaymentsInfo</SnippetName>
    ///                 <Parameters>2</Parameters>
    ///             </UsedSnippet>
    ///             <UsedSnippet>
    ///             ...
    ///             ...
    ///             ...
    ///         </Items>
    ///     </UsedSnippetsCollection>
    /// </summary>
    public class UsedSnippetsCollection : XMLParametersCollectionBase<UsedSnippet>
    {
        public void AddSnippetIfNew(string snippetName, int parametersCount)
        {
            if (Items == null)
            {
                Items = new List<UsedSnippet>();
            }
            else if (Items.Any(s => s.SnippetName.Equals(snippetName, StringComparison.OrdinalIgnoreCase) && 
                                        s.Parameters == parametersCount))
            {
                return;
            }

            Items.Add(new UsedSnippet
            {
                SnippetName = snippetName,
                Parameters = parametersCount
            });
        }
    }

    public class UsedSnippet
    {
        public string SnippetName { get; set; }
        public int Parameters { get; set; }
    }
}
