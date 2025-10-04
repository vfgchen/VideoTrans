
using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    public class VideoAudioSrtsMergeTranslator : IVideoAudioSrtsMergeTranslator
    {
        private readonly ILogger<VideoAudioSrtsMergeTranslator> logger;
        private readonly IVideoProcessor videoProcessor;

        public VideoAudioSrtsMergeTranslator(
            ILogger<VideoAudioSrtsMergeTranslator> logger,
            IVideoProcessor videoProcessor)
        {
            this.logger = logger;
            this.videoProcessor = videoProcessor;
        }

        public async Task<string> TranslateAsync(string zhAudioPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;
            var fromLang = context.FromLang;
            var toLang = context.ToLang;

            var noAudioVideoPath = filePathHelper.Path_NoAudioVideo();
            var zhSrtPath = filePathHelper.Path_SrtWithLang(toLang);
            var enSrtPath = filePathHelper.Path_SrtWithLang(fromLang);
            var zhVideoPath = filePathHelper.Path_Mp4VideoWithLang(toLang);

            await videoProcessor.MergeVideoAudioSubtitleAsync(
                noAudioVideoPath, zhAudioPath, zhSrtPath, enSrtPath, zhVideoPath);

            return zhVideoPath;
        }
    }
}
