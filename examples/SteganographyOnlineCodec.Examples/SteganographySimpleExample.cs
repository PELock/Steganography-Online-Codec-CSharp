/******************************************************************************
 *
 * Steganography Online Codec WebApi interface usage example.
 *
 * In this example shows how to hide an encrypted secret message in an image file.
 *
 * Version      : v1.00
 * Language     : C#
 * Author       : Bartosz Wójcik (original example)
 * Project      : https://www.pelock.com/products/steganography-online-codec
 * Homepage     : https://www.pelock.com
 *
 * @copyright Copyright (c) 2020-2026 PELock LLC
 * @license Apache-2.0
 *
 *****************************************************************************/

using PELock;

namespace PELock.Examples;

public static class SteganographySimpleExample
{
    public static async Task RunAsync()
    {
        using var codec =
            new SteganographyOnlineCodec("YOUR-WEB-API-KEY");

        const string inputFile = "input_file.jpg";
        const string secretMessage = "Secret message";
        const string password = "Pa$$word";
        const string outputFile = "output_file_with_hidden_secret_message.png";

        try
        {
            await codec.EncodeAsync(inputFile, secretMessage, password, outputFile).ConfigureAwait(false);
            Console.WriteLine("Secret messaged encoded and saved to the output PNG file.");
        }
        catch (SteganographyApiException err)
        {
            Console.Error.WriteLine("Encoding failed: " + err.Message);
        }
    }
}
