
using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    public class WavAudioToFromLangSrtTranslator : IWavAudioToFromLangSrtTranslator
    {
        private readonly ILogger<WavAudioToFromLangSrtTranslator> logger;
        private readonly IAudioProcessor audioProcessor;
        private readonly ISubtitleProcessor subtitleProcessor;

        public WavAudioToFromLangSrtTranslator(
            ILogger<WavAudioToFromLangSrtTranslator> logger,
            IAudioProcessor audioProcessor,
            ISubtitleProcessor subtitleProcessor)
        {
            this.logger = logger;
            this.audioProcessor = audioProcessor;
            this.subtitleProcessor = subtitleProcessor;
        }

        public async Task<string> TranslateAsync(string audioPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;
            var fromLang = context.FromLang;

            // 语音识别
            var subtitles = await audioProcessor.RecognizeSpeechAsync(audioPath, fromLang);

            // 保存字幕
            var enSrtPath = filePathHelper.Path_SrtWithLang(fromLang);
            await subtitleProcessor.WriteSubtitleAsync(subtitles, enSrtPath);
            return enSrtPath;
        }
    }
}
