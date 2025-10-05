
using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    public class VideoToWavAudioTranslator : IVideoToWavAudioTranslator
    {
        private readonly ILogger<VideoToWavAudioTranslator> logger;
        private readonly IVideoProcessor videoProcessor;

        public VideoToWavAudioTranslator(
            ILogger<VideoToWavAudioTranslator> logger,
            IVideoProcessor videoProcessor)
        {
            this.logger = logger;
            this.videoProcessor = videoProcessor;
        }

        public async Task<string> TranslateAsync(string videoPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;
            var fromLang = context.FromLang;

            var wavAudioPath = filePathHelper.Path_WavAudioWithLang(fromLang);
            await videoProcessor.ExtractAudioStreamAsync(videoPath, wavAudioPath, "wav");
            logger.LogInformation($"提取{fromLang}音频完成: {wavAudioPath}");
            return wavAudioPath;
        }
    }
}
