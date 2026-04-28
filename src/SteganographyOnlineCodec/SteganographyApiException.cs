/******************************************************************************
 *
 * Exception thrown when the API returns a non-success error code or HTTP failure.
 *
 * @copyright Copyright (c) 2021-2026 PELock LLC
 * @license Apache-2.0
 *
 *****************************************************************************/

using System;
using System.Text.Json;

namespace PELock;

/// <summary>
/// Thrown when <see cref="Errors.Success"/> was not returned (or networking/parse failures).
/// Inspect <see cref="Error"/> and optional <see cref="Raw"/> for limit details (e.g. <c>limits</c>).
/// </summary>
public sealed class SteganographyApiException : Exception
{
    /// <summary>API error code (see <see cref="Errors"/>).</summary>
    public int Error { get; }

    /// <summary>Optional full JSON payload from the server for diagnostics.</summary>
    public JsonElement? Raw { get; }

    /// <summary>
    /// Textual detail from the server (REST field <c>error_message</c>) — aliases <see cref="Exception.Message"/>.
    /// </summary>
    public string ErrorMessage => base.Message ?? string.Empty;

    public SteganographyApiException(int error, string? message, JsonElement? raw = null, Exception? inner = null)
        : base(message ?? $"API error code {error}", inner)
    {
        Error = error;
        Raw = raw;
    }
}
