using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    // Google文本翻译器
    public class GoogleTextTranslator : ITextTranslator
    {
        private readonly ILogger<GoogleTextTranslator> logger;
        private readonly HttpClient httpClient;

        public GoogleTextTranslator(
            ILogger<GoogleTextTranslator> logger,
            HttpClient httpClient)
        {
            this.logger = logger;
            this.httpClient = httpClient;
        }

        public Task<string> TranslateAsync(string input, TranslateContext context)
        {
            // 使用Google非官方API翻译
            logger.LogDebug($"翻译发送: {input}");
            return TranslateUsingGoogleAsync(input, context.FromLang, context.ToLang);
        }

        private async Task<string> TranslateUsingGoogleAsync(string text, string fromLang, string toLang)
        {
            var baseUrl = "https://translate.googleapis.com/translate_a/single";
            var url = $"{baseUrl}?client=gtx&sl={fromLang}&tl={toLang}&dt=t&q={Uri.EscapeDataString(text)}";

            var response = await httpClient.GetStringAsync(url);
            return ParseGoogleTranslation(response);
        }

        private string ParseGoogleTranslation(string jsonResponse)
        {
            try
            {
                var jsonArray = JsonSerializer.Deserialize<JsonElement>(jsonResponse);
                var translatedParts = jsonArray[0].EnumerateArray();

                var result = new StringBuilder();
                foreach (var part in translatedParts)
                {
                    result.Append(part[0].GetString());
                }

                return result.ToString();
            }
            catch
            {
                return jsonResponse;
            }
        }
    }
}