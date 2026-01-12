namespace Aruba.Business.ReadModel.TECHNORAIL.ESecurity.SubConservation
{
    public class SuspendReminder
    {
        public int IDComunicationType { get; }
        public bool Login { get; }
        public bool Pec { get; }

        public SuspendReminder(
        int idComunicationType,
        bool login,
        bool pec
            )
        {
            IDComunicationType = idComunicationType;
            Login = login;
            Pec = pec;
        }


    }
}
