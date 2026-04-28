/******************************************************************************
 *
 * DTO shapes for typical Web API responses (camelCase JSON).
 *
 * @copyright Copyright (c) 2021-2026 PELock LLC
 * @license Apache-2.0
 *
 *****************************************************************************/

namespace PELock;

/// <summary>License block returned by the API.</summary>
public sealed class LicenseInfo
{
    public bool ActivationStatus { get; set; }

    /// <remarks>Availability depends on activation status.</remarks>
    public string? UserName { get; set; }

    /// <summary>0 personal, 1 company (per service semantics).</summary>
    public int? Type { get; set; }

    public int? UsagesTotal { get; set; }

    public int? UsagesCount { get; set; }
}

/// <summary>Current limits returned by login (and echoed on encode/decode).</summary>
public sealed class LimitsInfo
{
    public int MaxPasswordLen { get; set; }

    /// <summary>-1 means unlimited where applicable.</summary>
    public int MaxMessageLen { get; set; }

    public long MaxFileSize { get; set; }
}

/// <summary>Result of <see cref="SteganographyOnlineCodec.LoginAsync"/>.</summary>
public sealed class LoginResult
{
    public LicenseInfo? License { get; set; }

    public LimitsInfo? Limits { get; set; }
}

/// <summary>Result of <see cref="SteganographyOnlineCodec.EncodeAsync"/>.</summary>
public sealed class EncodeResult
{
    public LicenseInfo? License { get; set; }

    public LimitsInfo? Limits { get; set; }
}

/// <summary>Result of <see cref="SteganographyOnlineCodec.DecodeAsync"/>.</summary>
public sealed class DecodeResult
{
    public string? Message { get; set; }

    public LicenseInfo? License { get; set; }

    public LimitsInfo? Limits { get; set; }
}
