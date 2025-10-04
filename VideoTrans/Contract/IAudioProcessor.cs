using Whisper.net.Ggml;

namespace VideoTrans.Contract
{
    /// <summary>
    /// 音频处理器
    /// </summary>
    public interface IAudioProcessor
    {
        /// <summary>
        /// 获取音频时长
        /// </summary>
        /// <param name="audioPath"></param>
        /// <returns></returns>
        Task<TimeSpan> GetAudioDurationAsync(string audioPath);

        /// <summary>
        /// 语音识别
        /// </summary>
        /// <param name="audioPath"></param>
        /// <param name="lang"></param>
        /// <returns></returns>
        Task<List<SubtitleItem>> RecognizeSpeechAsync(string audioPath, string lang = "en");

        /// <summary>
        /// Srt字幕配音
        /// </summary>
        /// <param name="srtPath"></param>
        /// <param name="outputPath"></param>
        /// <param name="voice"></param>
        /// <returns></returns>
        Task<string> SrtDubbingAsync(string srtPath, string outputPath, string voice = "zh-CN-XiaoxiaoNeural");
    }
}