using VideoTrans.Translators;

namespace VideoTrans.Contract
{
    public class TranslateContext
    {
        private FilePathHelper? _filePathHelper;
        public FilePathHelper FilePathHelper
        {
            get
            {
                if (_filePathHelper == null)
                    throw new TranslateException("未设置 FilePathHelper");
                return _filePathHelper;
            }
            set { _filePathHelper = value; }
        }

        public TranslateType TranslateType { get; set; } = TranslateType.TextTranslate;
        public int TextBatchSize { get; set; } = 50;
        public string DubbingVoice { get; set; } = "zh-CN-XiaoxiaoNeural";
        public string FromLang { get; set; } = "en";
        public string ToLang { get; set; } = "zh";
        public string Input { get; set; } = string.Empty;
        public string OutputDirectory { get; set; } = ".";
        public string Basename { get; set; } = string.Empty;
    }
}
