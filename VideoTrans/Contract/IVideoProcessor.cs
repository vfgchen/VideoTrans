namespace VideoTrans.Contract
{
    /// <summary>
    /// 视频处理器
    /// </summary>
    public interface IVideoProcessor
    {
        /// <summary>
        /// 提取音频流
        /// </summary>
        /// <param name="videoPath"></param>
        /// <param name="outputPath"></param>
        /// <param name="audioType">mp3, wav</param>
        /// <returns></returns>
        Task<string> ExtractAudioStreamAsync(string videoPath, string outputPath, string audioType = "wav");

        /// <summary>
        /// 提取视频流
        /// </summary>
        /// <param name="videoPath"></param>
        /// <param name="outputPath"></param>
        /// <returns></returns>
        Task<string> ExtractVideoStreamAsync(string videoPath, string outputPath);

        /// <summary>
        /// 合并视频音频和字幕
        /// </summary>
        /// <param name="videoPath"></param>
        /// <param name="audioPath"></param>
        /// <param name="zhSrtPath"></param>
        /// <param name="enSrtPath"></param>
        /// <param name="outputPath"></param>
        /// <returns></returns>
        Task<string> MergeVideoAudioSubtitleAsync(string videoPath, string audioPath, string zhSrtPath, string enSrtPath, string outputPath);
    }
}