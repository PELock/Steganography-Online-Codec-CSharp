/******************************************************************************
 *
 * Steganography Online Codec — error codes returned by the Web API.
 *
 * @copyright Copyright (c) 2021-2026 PELock LLC
 * @license Apache-2.0
 *
 *****************************************************************************/

namespace PELock;

/// <summary>
/// Numeric error codes returned by the Steganography Online Codec API.
/// </summary>
public static class Errors
{
    /// <summary>Cannot connect to the Web API interface (network error).</summary>
    public const int WebApiConnection = -1;

    /// <summary>Success.</summary>
    public const int Success = 0;

    /// <summary>Unknown error.</summary>
    public const int Unknown = 1;

    /// <summary>Message is too long for the selected image (use a larger image).</summary>
    public const int MessageTooLong = 2;

    /// <summary>Image file is too big (full version limits apply).</summary>
    public const int ImageTooBig = 3;

    /// <summary>Image file is invalid.</summary>
    public const int InvalidInput = 4;

    /// <summary>Image format is not supported.</summary>
    public const int InvalidImageFormat = 5;

    /// <summary>Image is malformed.</summary>
    public const int ImageMalformed = 6;

    /// <summary>Invalid password.</summary>
    public const int InvalidPassword = 7;

    /// <summary>Message exceeds the current license limit.</summary>
    public const int LimitMessage = 9;

    /// <summary>Password exceeds the current license limit.</summary>
    public const int LimitPassword = 10;

    /// <summary>Error while writing the output file.</summary>
    public const int OutputFile = 99;

    /// <summary>License key invalid, expired, or no credits remaining.</summary>
    public const int InvalidLicense = 100;
}
