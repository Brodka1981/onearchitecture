namespace Aruba.Interfaces.Notifications.ScriptGenerator.Entities
{
    public enum ReleaseStatuses
    {
        Developing = 1,
        ToRelease = 2,
        ScriptGenerated = 3,
        Released = 4
    }

    public enum TemplateStatuses
    {
        Active = 1,
        ApprovedFromDraft = 2,
        PostponedApprovedFromDraft = 3,
        Deleted = 4,
    }
}
