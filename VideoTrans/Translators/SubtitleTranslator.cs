
using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    // 字幕翻译器
    public class SubtitleTranslator : ISubtitleTranslator
    {
        private readonly ILogger<SubtitleTranslator> logger;
        private readonly ITextTranslator textTranslator;
        private readonly ISubtitleParser subtitleParser;
        private readonly ISubtitleProcessor subtitleProcessor;

        public SubtitleTranslator(
            ILogger<SubtitleTranslator> logger,
            ITextTranslator textTranslator,
            ISubtitleParser subtitleParser,
            ISubtitleProcessor subtitleProcessor)
        {
            this.logger = logger;
            this.textTranslator = textTranslator;
            this.subtitleParser = subtitleParser;
            this.subtitleProcessor = subtitleProcessor;
        }

        public async Task<List<SubtitleItem>> TranslateAsync(
            List<SubtitleItem> subtitles, TranslateContext context)
        {
            var batchSize = context.TextBatchSize;

            var results = new List<SubtitleItem>();
            int count = 0;
            foreach (var batch in subtitles.Batch(batchSize))
            {
                logger.LogInformation($"执行第{++count}批次字幕翻译, size = {batch.Count()}");
                var list = batch.Select(async item =>
                {
                    var text = await textTranslator.TranslateAsync(item.Text, context);
                    return item with { Text = text };
                });
                results.AddRange(await Task.WhenAll(list));
                await Task.Delay(200);
            }
            return results;
        }

        public async Task<string> TranslateAsync(string enSrtPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;
            var fromLang = context.FromLang;
            var toLang = context.ToLang;

            // 解析英文字幕
            var enSubtitles = subtitleParser.ParseSubtitle(enSrtPath);
            logger.LogInformation($"解析{fromLang}字幕完成: {enSrtPath}");

            // 英文字幕翻译成中文字幕
            var zhSubtitles = await TranslateAsync(enSubtitles, context);
            logger.LogInformation($"字幕翻译完成，字幕行数: {zhSubtitles.Count}");

            // 生成中文字幕
            var zhSrtPath = filePathHelper.Path_SrtWithLang(toLang);
            await subtitleProcessor.WriteSubtitleAsync(zhSubtitles, zhSrtPath);
            logger.LogInformation($"生成{toLang}字幕完成: {zhSrtPath}");

            return zhSrtPath;
        }
    }

    public static class IEnumerableExtensions
    {
        public static IEnumerable<IEnumerable<T>> Batch<T>(this IEnumerable<T> source, int size)
        {
            while (source.Any())
            {
                yield return source.Take(size);
                source = source.Skip(size);
            }
        }
    }
}
