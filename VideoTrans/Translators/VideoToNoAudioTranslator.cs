
using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    /// <summary>
    /// 提取无声视频
    /// </summary>
    public class VideoToNoAudioTranslator : IVideoToNoAudioTranslator
    {
        private readonly ILogger<VideoToNoAudioTranslator> logger;
        private readonly IVideoProcessor videoProcessor;

        public VideoToNoAudioTranslator(
            ILogger<VideoToNoAudioTranslator> logger,
            IVideoProcessor videoProcessor)
        {
            this.logger = logger;
            this.videoProcessor = videoProcessor;
        }

        public async Task<string> TranslateAsync(string videoPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;

            var noAudioPath = filePathHelper.Path_NoAudioVideo();
            await videoProcessor.ExtractVideoStreamAsync(videoPath, noAudioPath);
            logger.LogInformation($"提取无声视频完成: {noAudioPath}");
            return noAudioPath;
        }
    }
}
