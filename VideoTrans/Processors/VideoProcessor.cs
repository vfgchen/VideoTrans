
using System.Diagnostics;
using VideoTrans.Contract;
using VideoTrans.Util;

namespace VideoTrans.Processors
{
    // 视频处理器
    public class VideoProcessor : IVideoProcessor
    {
        // 提取无声视频
        // ffmpeg -i "demo.mp4" -an -vcodec copy "demo-noaudio.mp4"
        public async Task<string> ExtractVideoStreamAsync(string videoPath, string outputPath)
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $"-y -i \"{videoPath}\" -an -vcodec copy \"{outputPath}\"",
                UseShellExecute = false,
                CreateNoWindow = false
            };
            await ProcessUtil.ExecuteAsync(processInfo);
            return outputPath;
        }

        // 提取音频并以16khz输出
        // ffmpeg -y -i "demo.mp4" -acodec pcm_s16le -ar 16000 "demo-en.wav"
        public async Task<string> ExtractAudioStreamAsync(
            string videoPath, string outputPath, string audioType = "wav")
        {
            var arguments = "mp3".Equals(audioType, StringComparison.OrdinalIgnoreCase)
                ? $"-y -i \"{videoPath}\" -acodec libmp3lame -ar 16000 \"{outputPath}\""
                : $"-y -i \"{videoPath}\" -acodec pcm_s16le  -ar 16000 \"{outputPath}\"";
            var processInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = false
            };
            await ProcessUtil.ExecuteAsync(processInfo);
            return outputPath;
        }

        // 合并视频、音频、以及字幕
        // ffmpeg -y -i "demo-noaudio.mp4" -i "demo-zh.mp3" -i "demo-zh.srt" -c:v copy -c:a aac -strict experimental -c:s mov_text "output.mp4"
        //ffmpeg -y
        //    -i "demo-na.mp4"
        //    -i "demo-zh.mp3"
        //    -i "demo-zh.srt"
        //    -i "demo-en.srt"
        //    -map 0 -dn -ignore_unknown -map -0:s
        //    -map 1 -dn -ignore_unknown -map -1:s
        //    -map 2:0 -metadata:s:s:0 "language=zho"
        //    -map 3:0 -metadata:s:s:1 "language=eng"
        //    -vcodec copy
        //    -acodec aac
        //    -strict experimental
        //    -c:s mov_text "output.mp4"
        public async Task<string> MergeVideoAudioSubtitleAsync(string videoPath, string audioPath, string zhSrtPath, string enSrtPath, string outputPath)
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $"-y -i \"{videoPath}\" -i \"{audioPath}\" -i \"{zhSrtPath}\" -i \"{enSrtPath}\" -map 0 -dn -ignore_unknown -map -0:s -map 1 -dn -ignore_unknown -map -1:s -map 2:0 -metadata:s:s:0 language=zho -map 3:0 -metadata:s:s:1 language=eng -vcodec copy -acodec copy -strict experimental -c:s mov_text \"{outputPath}\"",
                UseShellExecute = false,
                CreateNoWindow = false
            };
            await ProcessUtil.ExecuteAsync(processInfo);
            return outputPath;
        }

    }
}
