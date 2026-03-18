namespace ClientSessionLog.Web.Configuration;

public sealed class WorkbookOptions
{
    public const string SectionName = "Workbook";

    public string DriveItemId { get; set; } = string.Empty;

    public string ClientMasterTableName { get; set; } = "ClientMaster";

    public string ClientHoursTableName { get; set; } = "ClientHours";

    public string SyncIdColumnName { get; set; } = "SyncId";
}
