using System;

namespace Aruba.Managment.DAL
{
    public partial class AuthModelEntities
    {
        public const string Metadata = "res://*/AuthModel.csdl|res://*/AuthModel.ssdl|res://*/AuthModel.msl";

        public AuthModelEntities(string connectionString)
            : base(connectionString)
        { }
    }
}