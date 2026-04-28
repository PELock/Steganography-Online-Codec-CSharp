/******************************************************************************
 *
 * Steganography Online Codec WebApi interface usage example.
 *
 * In this example we will verify our activation key status.
 *
 * Version      : v1.00
 * Language     : C#
 * Author       : Bartosz Wójcik
 * Project      : https://www.pelock.com/products/steganography-online-codec
 * Homepage     : https://www.pelock.com
 *
 * @copyright Copyright (c) 2020-2026 PELock LLC
 * @license Apache-2.0
 *
 *****************************************************************************/

using PELock;

namespace PELock.Examples;

public static class SteganographyIsDemo
{
    public static async Task RunAsync()
    {
        using var codec =
            new SteganographyOnlineCodec("YOUR-WEB-API-KEY");

        try
        {
            LoginResult result =
                await codec.LoginAsync().ConfigureAwait(false);

            string versionType = result.License?.ActivationStatus == true ? "full" : "demo";
            Console.WriteLine($"You are running in {versionType} version");

            if (result.License?.ActivationStatus == true)
            {
                Console.WriteLine($"Registered for - {result.License!.UserName}");
                string licenseType = result.License.Type == 0 ? "personal" : "company";
                Console.WriteLine($"License type - {licenseType}");
                Console.WriteLine($"Total number of purchased usage credits - {result.License.UsagesTotal}");
                Console.WriteLine($"Remaining number of usage credits - {result.License.UsagesCount}");
            }

            if (result.Limits != null)
            {
                Console.WriteLine($"Max. password length - {result.Limits.MaxPasswordLen}");
                string msgLen = result.Limits.MaxMessageLen == -1
                    ? "unlimited"
                    : result.Limits.MaxMessageLen.ToString();
                Console.WriteLine($"Max. message length - {msgLen}");
                Console.WriteLine($"Max. input image file size - {codec.ConvertSize(result.Limits.MaxFileSize)}");
            }
        }
        catch (SteganographyApiException err)
        {
            Console.Error.WriteLine("Login failed: " + (!string.IsNullOrEmpty(err.Message) ? err.Message : $"Error code {err.Error}"));
        }
    }
}
