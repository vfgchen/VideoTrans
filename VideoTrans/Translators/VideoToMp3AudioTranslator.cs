using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    public class VideoToMp3AudioTranslator : IVideoToMp3AudioTranslator
    {
        private readonly ILogger<VideoToMp3AudioTranslator> logger;
        private readonly IVideoProcessor videoProcessor;

        public VideoToMp3AudioTranslator(
            ILogger<VideoToMp3AudioTranslator> logger,
            IVideoProcessor videoProcessor)
        {
            this.logger = logger;
            this.videoProcessor = videoProcessor;
        }

        public async Task<string> TranslateAsync(string videoPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;
            var fromLang = context.FromLang;

            var wavAudioPath = filePathHelper.Path_Mp3AudioWithLang(fromLang);
            await videoProcessor.ExtractAudioStreamAsync(videoPath, wavAudioPath, "mp3");
            logger.LogInformation($"提取{fromLang}音频完成: {wavAudioPath}");
            return wavAudioPath;
        }
    }
}
