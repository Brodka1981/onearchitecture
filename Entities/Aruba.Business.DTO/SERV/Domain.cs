using System;

namespace Aruba.Business.DTO
{
    public class Domain
    {
        private string fullName;

        public Domain()
        { }

        public Domain(string fullName)
        {
            if (fullName == null)
            {
                throw new ArgumentNullException("fullName");
            }
            FullName = fullName;
        }

        /// <summary>
        /// Gets or sets the full name of the domain.
        /// </summary>
        /// <value>
        /// The full name of the domain.
        /// </value>
        public string FullName
        {
            get
            {
                return fullName;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value");
                }

                var preparedValue = value.ToLowerInvariant().Replace(" ", "");

                var tldIndex = preparedValue.EndsWith(".name")
                    ? preparedValue.LastIndexOf('.')
                    : preparedValue.IndexOf('.');

                SecondLevelName = preparedValue.Substring(0, tldIndex);
                TopLevelName = preparedValue.Substring(tldIndex + 1);

                fullName = preparedValue;
            }
        }

        /// <summary>
        /// Gets the top level part of the domain.
        /// </summary>
        /// <value>
        /// The top level part of the domain.
        /// </value>
        public string TopLevelName { get; private set; }

        /// <summary>
        /// Gets the second level part of the domain.
        /// </summary>
        /// <value>
        /// The second level part of the domain.
        /// </value>
        public string SecondLevelName { get; private set; }
    }
}
