using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    public class VideoAndAudioSplitTranslator : IVideoAndAudioSplitTranslator
    {
        private readonly ILogger<VideoAndAudioSplitTranslator> logger;
        private readonly IVideoToNoAudioTranslator videoToNoAudioTranslator;
        private readonly IVideoToWavAudioTranslator videoToWavAudioTranslator;

        public VideoAndAudioSplitTranslator(
            ILogger<VideoAndAudioSplitTranslator> logger,
            IVideoToNoAudioTranslator videoToNoAudioTranslator,
            IVideoToWavAudioTranslator videoToWavAudioTranslator)
        {
            this.logger = logger;
            this.videoToNoAudioTranslator = videoToNoAudioTranslator;
            this.videoToWavAudioTranslator = videoToWavAudioTranslator;
        }

        public async Task<string> TranslateAsync(string mediaPath, TranslateContext context)
        {
            await videoToNoAudioTranslator.TranslateAsync(mediaPath, context);
            return await videoToWavAudioTranslator.TranslateAsync(mediaPath, context);
        }
    }
}
