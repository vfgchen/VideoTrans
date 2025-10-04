
using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    public class VideoToToLangSrtTranslator : IVideoToToLangSrtTranslator
    {
        private readonly ILogger<VideoToToLangSrtTranslator> logger;
        private readonly IVideoToFromLangSrtTranslator videoToFromLangSrtTranslator;
        private readonly ISubtitleTranslator subtitleTranslator;

        public VideoToToLangSrtTranslator(
            ILogger<VideoToToLangSrtTranslator> logger,
            IVideoToFromLangSrtTranslator videoToFromLangSrtTranslator,
            ISubtitleTranslator subtitleTranslator)
        {
            this.logger = logger;
            this.videoToFromLangSrtTranslator = videoToFromLangSrtTranslator;
            this.subtitleTranslator = subtitleTranslator;
        }

        public async Task<string> TranslateAsync(string mediaPath, TranslateContext context)
        {
            var translators = new List<IMediaTranslator<string>>
            {
                videoToFromLangSrtTranslator,
                subtitleTranslator,
            };

            var input = mediaPath;
            foreach (var translator in translators)
            {
                input = await translator.TranslateAsync(input, context);
            }
            return input;
        }
    }
}
