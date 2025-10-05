
using System.Reflection;

namespace VideoTrans.Contract
{
    public enum TranslateType
    {
        [Translator(typeof(ITextTranslator))]
        TextTranslate,

        [Translator(typeof(ISubtitleTranslator))]
        SubtitleTranslate,

        [Translator(typeof(IAudioTranslator))]
        AudioTranslate,

        [Translator(typeof(IVideoTranslator))]
        VideoTranslate,


        [Translator(typeof(IVideoToNoAudioTranslator))]
        VideoToNoAudio,

        [Translator(typeof(IVideoToWavAudioTranslator))]
        VideoToWavAudio,

        [Translator(typeof(IVideoToMp3AudioTranslator))]
        VideoToMp3Audio,

        [Translator(typeof(IWavAudioToFromLangSrtTranslator))]
        WavAudioToFromLangSrt,

        [Translator(typeof(IToLangSrtToAudioTranslator))]
        ToLangSrtToAudio,

        [Translator(typeof(IVideoAudioSrtsMergeTranslator))]
        VideoAudioSrtsMerge,


        [Translator(typeof(IVideoAndAudioSplitTranslator))]
        VideoAndAudioSplit,

        [Translator(typeof(IVideoToFromLangSrtTranslator))]
        VideoToFromLangSrt,

        [Translator(typeof(IVideoToToLangSrtTranslator))]
        VideoToToLangSrt
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class TranslatorAttribute : Attribute
    {
        public Type TranslatorType { get; init; }

        public TranslatorAttribute(Type translatorType)
        {
            TranslatorType = translatorType;
        }
    }

    public static class TranslateType_Extensions
    {
        public static Type? GetTranslatorType(this TranslateType mediaType)
        {
            return mediaType.GetType()
                .GetField(mediaType.ToString())
                ?.GetCustomAttribute<TranslatorAttribute>()
                ?.TranslatorType;
        }
    }
}
