using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    public class VideoToFromLangSrtTranslator : IVideoToFromLangSrtTranslator
    {
        private readonly ILogger<VideoToFromLangSrtTranslator> logger;
        private readonly IVideoAndAudioSplitTranslator videoAndAudioSplitTranslator;
        private readonly IWavAudioToFromLangSrtTranslator wavAudioToFromLangSrtTranslator;

        public VideoToFromLangSrtTranslator(
            ILogger<VideoToFromLangSrtTranslator> logger,
            IVideoAndAudioSplitTranslator videoAndAudioSplitTranslator,
            IWavAudioToFromLangSrtTranslator wavAudioToFromLangSrtTranslator)
        {
            this.logger = logger;
            this.videoAndAudioSplitTranslator = videoAndAudioSplitTranslator;
            this.wavAudioToFromLangSrtTranslator = wavAudioToFromLangSrtTranslator;
        }

        public async Task<string> TranslateAsync(string videoPath, TranslateContext context)
        {
            List<IMediaTranslator<string>> translators = new List<IMediaTranslator<string>>
            {
                videoAndAudioSplitTranslator,
                wavAudioToFromLangSrtTranslator
            };

            var input = videoPath;
            foreach (var translator in translators)
            {
                input = await translator.TranslateAsync(input, context);
            }
            return input;
        }
    }
}
