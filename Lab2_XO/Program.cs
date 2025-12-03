using System;
using System.Threading.Tasks;
using Amazon;
using Amazon.Comprehend;
using Amazon.Comprehend.Model;

namespace AwsComprehendDemo
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var client = new AmazonComprehendClient(
    "AKIATW6FJBNK5PWISGFU",
    "0mk0JmjLFLoZ4oNyPrh/j8pZWKzodeLv17itpfsO",
    Amazon.RegionEndpoint.USEast1

);




            Console.WriteLine("Введiть текст:");
            string text = Console.ReadLine();

            // LANGUAGE
            var langResponse = await client.DetectDominantLanguageAsync(new DetectDominantLanguageRequest
            {
                Text = text
            });

            var lang = langResponse.Languages[0].LanguageCode;
            Console.WriteLine($"Мова: {lang}");

            // SENTIMENT
            var sentimentResponse = await client.DetectSentimentAsync(new DetectSentimentRequest
            {
                Text = text,
                LanguageCode = lang
            });

            Console.WriteLine($"Тональнiсть: {sentimentResponse.Sentiment}");

            // ENTITIES
            var entitiesResponse = await client.DetectEntitiesAsync(new DetectEntitiesRequest
            {
                Text = text,
                LanguageCode = lang
            });

            Console.WriteLine("Сутностi:");
            foreach (var e in entitiesResponse.Entities)
            {
                Console.WriteLine($"- {e.Text} ({e.Type})");
            }

            // KEY PHRASES
            var phrasesResponse = await client.DetectKeyPhrasesAsync(new DetectKeyPhrasesRequest
            {
                Text = text,
                LanguageCode = lang
            });

            Console.WriteLine("Ключовi фрази:");
            foreach (var kp in phrasesResponse.KeyPhrases)
            {
                Console.WriteLine($"- {kp.Text}");
            }

            Console.WriteLine("\nГотово!");
            Console.ReadKey();
        }
    }
}
