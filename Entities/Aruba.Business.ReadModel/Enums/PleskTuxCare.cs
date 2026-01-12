namespace Aruba.Business.ReadModel.Enums
{
    public enum PleskTuxCareQueueStatuses : int
    {
        Inserita = 0,
        PresaInCarico = 1,
        Eseguita = 2,
        Errore = -1
    }

    public enum PleskTuxCareQueueOperationTypes : int
    {
        Add = 1,
        Del = 2
    }
}
