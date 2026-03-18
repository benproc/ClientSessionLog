namespace ClientSessionLog.Web.Integrations.GraphWorkbook;

public sealed class WorkbookTableColumn
{
    public required string Name { get; init; }

    public int Index { get; init; }
}

public sealed class WorkbookTableRow
{
    public int Index { get; init; }

    public IReadOnlyList<string> Values { get; init; } = Array.Empty<string>();
}

public sealed class WorkbookAppendResult
{
    public int RowIndex { get; init; }

    public IReadOnlyList<string> Values { get; init; } = Array.Empty<string>();
}
