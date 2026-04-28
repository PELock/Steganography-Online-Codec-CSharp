/******************************************************************************
 *
 * Steganography Online Codec WebApi interface usage example.
 *
 * In this example, we will see how to hide an encrypted message in an
 * image file using our codec.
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

public static class SteganographyHideSecretMessage
{
    public static async Task RunAsync()
    {
        using var codec =
            new SteganographyOnlineCodec("YOUR-WEB-API-KEY");

        const string inputFilePath = "input_file.webp";
        const string secretMessage = "Secret message";
        const string password = "Pa$$word";
        const string outputFilePath = "output_file_with_hidden_secret_message.png";

        try
        {
            EncodeResult result =
                await codec.EncodeAsync(inputFilePath, secretMessage, password, outputFilePath)
                    .ConfigureAwait(false);

            string versionType = result.License?.ActivationStatus == true ? "full" : "demo";
            Console.WriteLine($"You are running in {versionType} version");

            Console.WriteLine($"Secret messaged encoded and saved to {outputFilePath}");

            if (result.License?.UsagesCount.HasValue ?? false)
                Console.WriteLine($"Remaining number of usage credits - {result.License!.UsagesCount!.Value}");
        }
        catch (SteganographyApiException err)
        {
            int errorCode = err.Error;

            switch (errorCode)
            {
                case Errors.InvalidInput:
                    Console.WriteLine($"Invalid input file {inputFilePath} or file doesn't exist");
                    break;

                case Errors.MessageTooLong:
                    Console.WriteLine("Message is too long for the provided image file, use larger file");
                    break;

                case Errors.ImageTooBig:
                    long? mx = ExampleRawHelpers.TryGetLimitLong(err, "maxFileSize");
                    Console.WriteLine(
                        $"Image file is too big, current limit is set to {(mx.HasValue ? mx.Value.ToString() : "unknown")}");
                    break;

                case Errors.LimitMessage:
                    long? maxMsgLen = ExampleRawHelpers.TryGetLimitLong(err, "maxMessageLen");
                    Console.WriteLine(
                        $"Message is too long, current limit is set to {(maxMsgLen.HasValue ? maxMsgLen.Value.ToString() : "unknown")}");
                    break;

                case Errors.LimitPassword:
                    long? maxPwLen = ExampleRawHelpers.TryGetLimitLong(err, "maxPasswordLen");
                    Console.WriteLine(
                        $"Password is too long, current limit is set to {(maxPwLen.HasValue ? maxPwLen.Value.ToString() : "unknown")}");
                    break;

                case Errors.InvalidPassword:
                    Console.WriteLine("Invalid password");
                    break;

                default:
                    Console.WriteLine($"An error occurred: {(string.IsNullOrEmpty(err.Message) ? $"Error code {errorCode}" : err.Message)}");
                    break;
            }
        }
    }
}
