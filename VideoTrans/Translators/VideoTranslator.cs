
using Microsoft.Extensions.Logging;
using VideoTrans.Contract;
namespace VideoTrans.Translators
{
    // 视频翻译器
    public class VideoTranslator : IVideoTranslator
    {
        private readonly ILogger<VideoTranslator> logger;
        private readonly IVideoProcessor videoProcessor;
        private readonly IAudioTranslator audioTranslator;

        public VideoTranslator(
            ILogger<VideoTranslator> logger,
            IVideoProcessor videoProcessor,
            IAudioTranslator audioTranslator)
        {
            this.logger = logger;
            this.videoProcessor = videoProcessor;
            this.audioTranslator = audioTranslator;
        }

        public async Task<string> TranslateAsync(string videoPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;

            // 视频和音频分离
            var videoNoAudioPath = filePathHelper.Path_NoAudioVideo();
            await videoProcessor.ExtractVideoStreamAsync(videoPath, videoNoAudioPath);
            logger.LogInformation($"分离无声视频完成: {videoNoAudioPath}");
            
            // 必须是wav后缀
            var enAudioPath = filePathHelper.Path_WavAudioWithLang(context.FromLang);
            await videoProcessor.ExtractAudioStreamAsync(videoPath, enAudioPath);
            logger.LogInformation($"分离Wav音频完成: {enAudioPath}");

            // Wav音频翻译
            var zhAudioPath = await audioTranslator.TranslateAsync(
                filePathHelper.Path_WavAudioWithLang(context.FromLang), context);
            logger.LogInformation($"Wav音频翻译完成，生成配音文件: {zhAudioPath}");

            // 合并视频音频字幕
            var zhVideoPath = filePathHelper.Path_Mp4VideoWithLang(context.ToLang);
            await videoProcessor.MergeVideoAudioSubtitleAsync(
                videoNoAudioPath,
                zhAudioPath,
                zhSrtPath: filePathHelper.Path_SrtWithLang(context.ToLang),
                enSrtPath: filePathHelper.Path_SrtWithLang(context.FromLang),
                zhVideoPath);

            return zhVideoPath;
        }
    }
}
