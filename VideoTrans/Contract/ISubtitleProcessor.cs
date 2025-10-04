namespace VideoTrans.Contract
{
    /// <summary>
    /// 字幕处理器
    /// </summary>
    public interface ISubtitleProcessor
    {
        /// <summary>
        /// 字幕写入到文件
        /// </summary>
        /// <param name="subtitleItems"></param>
        /// <param name="outputPath"></param>
        /// <returns></returns>
        Task<string> WriteSubtitleAsync(List<SubtitleItem> subtitleItems, string outputPath);
    }
}