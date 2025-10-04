
namespace VideoTrans.Translators
{
    public class TranslateConfig
    {
        public string FromLang {  get; set; } = "en";
        public string ToLang { get; set; } = "zh";
        public string DubbingVoice { get; set; } = "";
        public string OutputDirectory { get; set; } = ".";
        public string Basename { get; set; } = "";
    }
}
