/******************************************************************************
 *
 * Helpers for inspecting optional Raw JSON payloads on errors.
 *
 * @copyright Copyright (c) 2020-2026 PELock LLC
 * @license Apache-2.0
 *
 *****************************************************************************/

using System.Text.Json;
using PELock;

namespace PELock.Examples;

internal static class ExampleRawHelpers
{
    internal static long? TryGetLimitLong(SteganographyApiException ex, string propertyName)
    {
        if (!ex.Raw.HasValue)
            return null;
        JsonElement root = ex.Raw.Value;
        if (!root.TryGetProperty("limits", out JsonElement limits))
            return null;
        if (!limits.TryGetProperty(propertyName, out JsonElement p) || p.ValueKind != JsonValueKind.Number)
            return null;

        return p.TryGetInt64(out long lg)
            ? lg
            : (long)Math.Round(p.GetDouble(), MidpointRounding.AwayFromZero);
    }
}
