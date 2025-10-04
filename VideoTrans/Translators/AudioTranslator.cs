
using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    // 音频翻译器
    public class AudioTranslator : IAudioTranslator
    {
        private readonly ILogger<AudioTranslator> logger;
        private readonly IAudioProcessor audioProcessor;
        private readonly ISubtitleProcessor subtitleProcessor;
        private readonly ISubtitleTranslator subtitleTranslator;

        public AudioTranslator(
                ILogger<AudioTranslator> logger,
                IAudioProcessor audioProcessor,
                ISubtitleProcessor subtitleProcessor,
                ISubtitleTranslator subtitleTranslator
            )
        {
            this.logger = logger;
            this.audioProcessor = audioProcessor;
            this.subtitleProcessor = subtitleProcessor;
            this.subtitleTranslator = subtitleTranslator;
        }

        // 翻译音频
        public async Task<string> TranslateAsync(string audioPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;
            var fromLang = context.FromLang;
            var toLang = context.ToLang;
            var translateBatchSize = context.TextBatchSize;
            var dubbingVoice = context.DubbingVoice;

            // 语音识别fromLang字幕
            var enSubtitles = await audioProcessor.RecognizeSpeechAsync(audioPath, fromLang);
            logger.LogInformation($"语音识别完成生成字幕条数: {enSubtitles.Count}");

            // 保存fromLang字幕
            string enSubtitlePath = filePathHelper.Path_SrtWithLang(fromLang);
            await subtitleProcessor.WriteSubtitleAsync(enSubtitles, enSubtitlePath);
            logger.LogInformation($"保存{fromLang}字幕: {enSubtitlePath}");

            // 字幕翻译
            var zhSubtitles = await subtitleTranslator.TranslateAsync(enSubtitles, context);
            logger.LogInformation($"{fromLang}字幕翻译完成");

            // 保存toLang字幕
            string zhSubtitlePath = filePathHelper.Path_SrtWithLang(toLang);
            await subtitleProcessor.WriteSubtitleAsync(zhSubtitles, zhSubtitlePath);
            logger.LogInformation($"保存{toLang}字幕: {zhSubtitlePath}");

            // 字幕配音toLang语音
            string zhAudioPath = filePathHelper.Path_Mp3AudioWithLang(toLang);
            await audioProcessor.SrtDubbingAsync(zhSubtitlePath, zhAudioPath, dubbingVoice);
            logger.LogInformation($"字幕配音完成，生成{toLang}配音文件: {zhAudioPath}");

            return zhAudioPath;
        }
    }
}
