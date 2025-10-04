using VideoTrans.Contract;

/// <summary>
/// 字幕解析器
/// </summary>
public interface ISubtitleParser
{
    /// <summary>
    /// 解析字幕文件
    /// </summary>
    /// <param name="subtitlePath"></param>
    /// <returns></returns>
    List<SubtitleItem> ParseSubtitle(string subtitlePath);
}