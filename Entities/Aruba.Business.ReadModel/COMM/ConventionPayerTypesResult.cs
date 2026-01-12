namespace Aruba.Business.ReadModel.COMM
{
    public class ConventionPayerTypesResult
    {
        public int ConventionPayerTypeID { get; }
        public string Name { get; }

        public ConventionPayerTypesResult(
            int conventionPayerTypeID,
            string name
            )
        {
            ConventionPayerTypeID = conventionPayerTypeID;
            Name = name;
        }
    }
}
