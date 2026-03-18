using System.ComponentModel.DataAnnotations;

namespace ClientSessionLog.Web.Models;

public sealed class SessionDraft
{
    [Required]
    public string ClientCode { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateOnly SessionDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Range(typeof(decimal), "0.1", "24")]
    public decimal Hours { get; set; } = 1m;

    [Required]
    public string VisitType { get; set; } = "p";

    [Range(typeof(decimal), "0", "1000000")]
    public decimal Fee { get; set; }

    [Required]
    public string Location { get; set; } = string.Empty;
}
