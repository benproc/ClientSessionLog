namespace ClientSessionLog.Web.Integrations.GraphWorkbook;

public interface IGraphWorkbookClient
{
    Task<IReadOnlyList<WorkbookTableColumn>> GetTableColumnsAsync(string tableName, CancellationToken cancellationToken);

    Task<IReadOnlyList<WorkbookTableRow>> GetTableRowsAsync(string tableName, CancellationToken cancellationToken);

    Task<WorkbookAppendResult> AppendTableRowAsync(string tableName, IReadOnlyList<string> values, CancellationToken cancellationToken);
}
