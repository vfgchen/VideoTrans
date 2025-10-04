namespace VideoTrans.Contract
{
    /// <summary>
    /// 字幕翻译器
    /// </summary>
    public interface ISubtitleTranslator : IMediaTranslator<string>
    {
        /// <summary>
        /// 翻译字幕
        /// </summary>
        /// <param name="subtitles"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        Task<List<SubtitleItem>> TranslateAsync(List<SubtitleItem> subtitles, TranslateContext context);
    }
}