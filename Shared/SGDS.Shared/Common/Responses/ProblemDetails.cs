
namespace SGDS.Shared.Common.Responses;

using System.Collections.Generic;

public sealed class ProblemDetails
{
    public string? Type { get; set; }

    public string? Title { get; set; }

    public int? Status { get; set; }

    public string? Detail { get; set; }

    public string? Instance { get; set; }

    public Dictionary<string, object>? Extensions { get; set; }
}