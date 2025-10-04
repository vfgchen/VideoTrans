using Microsoft.Extensions.Logging;
using VideoTrans.Contract;

namespace VideoTrans.Translators
{
    public class ToLangSrtToAudioTranslator : IToLangSrtToAudioTranslator
    {
        private readonly ILogger<ToLangSrtToAudioTranslator> logger;
        private readonly IAudioProcessor audioProcessor;

        public ToLangSrtToAudioTranslator(
            ILogger<ToLangSrtToAudioTranslator> logger,
            IAudioProcessor audioProcessor)
        {
            this.logger = logger;
            this.audioProcessor = audioProcessor;
        }

        public async Task<string> TranslateAsync(string zhSrtPath, TranslateContext context)
        {
            var filePathHelper = context.FilePathHelper;
            var toLang = context.ToLang;
            var voice = context.DubbingVoice;

            var zhAudioPath = filePathHelper.Path_Mp3AudioWithLang(toLang);
            await audioProcessor.SrtDubbingAsync(zhSrtPath, zhAudioPath, voice);
            return zhAudioPath;
        }
    }
}
