/******************************************************************************
 *
 * Steganography Online Codec Web API client.
 *
 * @copyright Copyright (c) 2021-2026 PELock LLC
 * @license Apache-2.0
 *
 *****************************************************************************/

using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace PELock;

/// <summary>
/// Client for the Steganography Online Codec Web API (<c>multipart/form-data</c> POST).
/// </summary>
public sealed class SteganographyOnlineCodec : IDisposable
{
    /// <summary>Default REST endpoint.</summary>
    public const string DefaultApiUrl = "https://www.pelock.com/api/steganography-online-codec/v1";

    readonly HttpClient _http;
    readonly string? _apiKey;
    readonly bool _disposeClient;
    readonly JsonSerializerOptions _jsonOptions;

    /// <inheritdoc cref="DefaultApiUrl" />
    public string ApiUrl { get; set; }

    /// <summary>
    /// Initializes a new client instance.
    /// </summary>
    /// <param name="apiKey">Activation key, or empty for demo mode.</param>
    /// <param name="httpClient">Optional shared <see cref="HttpClient"/>.</param>
    /// <param name="apiUrl">Override API base URL (default <see cref="DefaultApiUrl"/>).</param>
    public SteganographyOnlineCodec(string? apiKey = null, HttpClient? httpClient = null, string? apiUrl = null)
    {
        ApiUrl = string.IsNullOrWhiteSpace(apiUrl) ? DefaultApiUrl : apiUrl!;
        _apiKey = apiKey;
        if (httpClient is null)
        {
            _http = new HttpClient();
            _disposeClient = true;
        }
        else
            _http = httpClient;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true,
        };
    }

    /// <summary>Calls <c>login</c> — license and limits.</summary>
    public Task<LoginResult> LoginAsync(CancellationToken cancellationToken = default) =>
        LoginAsync(ApiUrl, cancellationToken);

    /// <inheritdoc cref="LoginAsync(CancellationToken)" />
    public async Task<LoginResult> LoginAsync(string apiUrl, CancellationToken cancellationToken = default)
    {
        JsonDocument json = await PostRequestAsync(apiUrl,
            new[] { ("command", (string?) "login") }, requireImage: false, imageBytes: null, imagePath: null,
            cancellationToken).ConfigureAwait(false);
        LoginResult dto = DeserializeRoot<LoginResult>(json)
                          ?? throw new SteganographyApiException(Errors.Unknown, "Malformed response");
        json.Dispose();
        return dto;
    }

    /// <summary>Hides message in image and writes PNG to <paramref name="outputImagePath"/>.</summary>
    public Task<EncodeResult> EncodeAsync(object inputImage, string messageToHide, string password,
        string outputImagePath, CancellationToken cancellationToken = default) =>
        EncodeAsync(inputImage, messageToHide, password, outputImagePath, ApiUrl, cancellationToken);

    /// <inheritdoc cref="EncodeAsync(object,string,string,string,CancellationToken)" />
    public async Task<EncodeResult> EncodeAsync(object inputImage, string messageToHide, string password,
        string outputImagePath, string apiUrl, CancellationToken cancellationToken = default)
    {
        ValidateEncodeArgs(inputImage, messageToHide, password, outputImagePath);
        ResolveImageInputs(inputImage, out byte[]? imgBytes, out string? imgPath);

        JsonDocument json = await PostRequestAsync(apiUrl,
                new[]
                {
                    ("command", (string?) "encode"),
                    ("message", messageToHide),
                    ("password", password),
                }, requireImage: true, imageBytes: imgBytes, imagePath: imgPath, cancellationToken)
            .ConfigureAwait(false);

        JsonElement root = json.RootElement;
        EncodeResult dto = DeserializeRoot<EncodeResult>(json)
                           ?? throw new SteganographyApiException(Errors.Unknown, "Malformed response");

        if (!root.TryGetProperty("encodedImage", out JsonElement enc) || enc.ValueKind != JsonValueKind.String)
        {
            json.Dispose();
            throw new SteganographyApiException(Errors.Unknown, "Missing encodedImage in response");
        }

        string b64 = enc.GetString() ?? string.Empty;
        byte[] pngBytes;
        try
        {
            pngBytes = Convert.FromBase64String(b64);
        }
        catch (Exception ex)
        {
            json.Dispose();
            throw new SteganographyApiException(Errors.Unknown, "Invalid base64 in encodedImage", inner: ex);
        }

        json.Dispose();

        try
        {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
            await File.WriteAllBytesAsync(outputImagePath, pngBytes, cancellationToken).ConfigureAwait(false);
#else
            await Task.Run(() => File.WriteAllBytes(outputImagePath, pngBytes), cancellationToken)
                .ConfigureAwait(false);
#endif
        }
        catch (Exception ex)
        {
            throw new SteganographyApiException(Errors.OutputFile, ex.Message, inner: ex);
        }

        return dto;
    }

    /// <summary>Extracts hidden message from PNG (path or bytes).</summary>
    public Task<DecodeResult> DecodeAsync(object inputImage, string password,
        CancellationToken cancellationToken = default) =>
        DecodeAsync(inputImage, password, ApiUrl, cancellationToken);

    /// <inheritdoc cref="DecodeAsync(object,string,CancellationToken)" />
    public async Task<DecodeResult> DecodeAsync(object inputImage, string password, string apiUrl,
        CancellationToken cancellationToken = default)
    {
        if (inputImage is null)
            throw new SteganographyApiException(Errors.InvalidInput, "input_image is required");
        if (string.IsNullOrEmpty(password))
            throw new SteganographyApiException(Errors.InvalidInput, "password is required");

        ResolveImageInputs(inputImage, out byte[]? imgBytes, out string? imgPath);

        JsonDocument json = await PostRequestAsync(apiUrl,
            new[]
            {
                ("command", (string?) "decode"),
                ("password", password),
            }, requireImage: true, imageBytes: imgBytes, imagePath: imgPath, cancellationToken).ConfigureAwait(false);

        DecodeResult dto = DeserializeRoot<DecodeResult>(json)
                           ?? throw new SteganographyApiException(Errors.Unknown, "Malformed response");
        json.Dispose();
        return dto;
    }

    static void ValidateEncodeArgs(object inputImage, string messageToHide, string password,
        string outputImagePath)
    {
        if (inputImage is null)
            throw new SteganographyApiException(Errors.InvalidInput, "input_image is required");
        if (string.IsNullOrEmpty(messageToHide))
            throw new SteganographyApiException(Errors.InvalidInput, "message_to_hide is required");
        if (string.IsNullOrEmpty(password))
            throw new SteganographyApiException(Errors.InvalidInput, "password is required");
        if (string.IsNullOrEmpty(outputImagePath))
            throw new SteganographyApiException(Errors.InvalidInput, "output_image_path is required");
    }

    static void ResolveImageInputs(object inputImage, out byte[]? imgBytes, out string? imgPath)
    {
        imgBytes = null;
        imgPath = null;

        switch (inputImage)
        {
            case string path:
                imgPath = path;
                break;
            case byte[] bytes:
                imgBytes = bytes;
                break;
            case Memory<byte> m:
                imgBytes = m.ToArray();
                break;
            case ReadOnlyMemory<byte> rm:
                imgBytes = rm.ToArray();
                break;
            default:
                throw new SteganographyApiException(Errors.InvalidInput,
                    "input_image must be a file path (string) or byte buffer");
        }
    }

    T? DeserializeRoot<T>(JsonDocument doc) =>
        JsonSerializer.Deserialize<T>(doc.RootElement.GetRawText(), _jsonOptions);

    async Task<JsonDocument> PostRequestAsync(
        string apiUrl,
        (string name, string? value)[] extraFields,
        bool requireImage,
        byte[]? imageBytes,
        string? imagePath,
        CancellationToken cancellationToken)
    {
        try
        {
            using MultipartFormDataContent form = new MultipartFormDataContent();
            form.Add(new StringContent(_apiKey ?? string.Empty), "key");

            foreach ((string name, string? value) in extraFields)
            {
                if (name.Length != 0 && value != null)
                    form.Add(new StringContent(value), name);
            }

            bool addedImage = !requireImage;

            if (requireImage)
            {
                if (imagePath != null)
                {
                    FileStream fileStream;
                    try
                    {
                        fileStream = new FileStream(imagePath, FileMode.Open, FileAccess.Read,
                            FileShare.Read, 4096, useAsync: true);
                    }
                    catch (Exception ex)
                    {
                        throw new SteganographyApiException(Errors.InvalidInput, ex.Message, inner: ex);
                    }

                    string fileName = Path.GetFileName(imagePath);
                    StreamContent imagePart = new StreamContent(fileStream);
                    MediaTypeHeaderValue mime = GuessImageMediaType(Path.GetExtension(fileName));
                    imagePart.Headers.ContentType = mime;
                    form.Add(imagePart, "image", fileName);
                    addedImage = true;
                }
                else if (imageBytes != null && imageBytes.Length > 0)
                {
                    ByteArrayContent bytePart = new ByteArrayContent(imageBytes);
                    bytePart.Headers.TryAddWithoutValidation("Content-Type", "application/octet-stream");
                    form.Add(bytePart, "image", "blob");
                    addedImage = true;
                }
            }

            if (requireImage && !addedImage)
                throw new SteganographyApiException(Errors.InvalidInput, "image is required");

            using HttpResponseMessage response =
                await _http.PostAsync(apiUrl, form, cancellationToken).ConfigureAwait(false);

            string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
                throw new SteganographyApiException(Errors.WebApiConnection,
                    $"HTTP {(int)response.StatusCode} — {Truncate(body)}");

            JsonDocument json;
            try
            {
                json = JsonDocument.Parse(body);
            }
            catch (Exception ex)
            {
                throw new SteganographyApiException(Errors.Unknown, "Invalid JSON from API", inner: ex);
            }

            if (!json.RootElement.TryGetProperty("error", out JsonElement errEl))
            {
                json.Dispose();
                throw new SteganographyApiException(Errors.Unknown,
                    "Malformed API response: missing error field");
            }

            int code = errEl.GetInt32();
            if (code == Errors.Success)
                return json;

            string? msg = json.RootElement.TryGetProperty("error_message", out JsonElement msgEl)
                ? msgEl.GetString()
                : null;

            JsonElement raw = json.RootElement.Clone();
            json.Dispose();
            throw new SteganographyApiException(code, msg ?? $"API error code {code}", raw);
        }
        catch (SteganographyApiException)
        {
            throw;
        }
        catch (Exception ex) when (!(ex is OperationCanceledException))
        {
            throw new SteganographyApiException(Errors.WebApiConnection, ex.Message, inner: ex);
        }
    }

    static MediaTypeHeaderValue GuessImageMediaType(string ext)
    {
        switch ((ext ?? string.Empty).Trim().ToLowerInvariant())
        {
            case ".jpg":
            case ".jpeg":
                return new MediaTypeHeaderValue("image/jpeg");
            case ".png":
                return new MediaTypeHeaderValue("image/png");
            case ".gif":
                return new MediaTypeHeaderValue("image/gif");
            case ".bmp":
                return new MediaTypeHeaderValue("image/bmp");
            case ".webp":
                return new MediaTypeHeaderValue("image/webp");
            default:
                return new MediaTypeHeaderValue("application/octet-stream");
        }
    }

    static string Truncate(string s)
    {
        if (string.IsNullOrEmpty(s) || s.Length <= 200)
            return s ?? string.Empty;
        return s.Substring(0, 200) + "…";
    }

    /// <summary>Human-readable size (aligned with legacy JS).</summary>
    public string ConvertSize(long sizeBytes)
    {
        if (sizeBytes < 0)
            return "0 bytes";
        if (sizeBytes == 0)
            return "0 bytes";

        string[] sizeName = new[] { "bytes", "kB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB" };

        double v = sizeBytes;
        int i = 0;
        while (v >= 1024 && i < sizeName.Length - 1)
        {
            v /= 1024;
            i++;
        }

        return $"{Math.Round(v * 100) / 100:0.##} {sizeName[i]}";
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposeClient)
            _http.Dispose();
    }
}
