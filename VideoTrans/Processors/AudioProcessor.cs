
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using VideoTrans.Contract;
using VideoTrans.Util;
using Whisper.net;
using Whisper.net.Ggml;

namespace VideoTrans.Processors
{
    // 音频处理器
    public class AudioProcessor : IAudioProcessor
    {

        private const string Key_Wishper_ModelDirectory = "Whisper:ModelDirectory";
        private const string Key_Wishper_ModelType = "Whisper:ModelType";

        private string modelDirectory = "./whispermodels";
        private GgmlType modelType = GgmlType.BaseEn;

        private readonly ILogger<AudioProcessor> logger;
        private readonly IConfiguration configuration;

        public AudioProcessor(
            ILogger<AudioProcessor> logger,
            IConfiguration configuration)
        {
            this.logger = logger;
            this.configuration = configuration;

            var modelDirectory = configuration[Key_Wishper_ModelDirectory];
            if (!string.IsNullOrWhiteSpace(modelDirectory))
            {
                this.modelDirectory = modelDirectory;
            }

            if (Enum.TryParse<GgmlType>(configuration[Key_Wishper_ModelType], out var modelType))
            {
                this.modelType = modelType;
            }
        }

        // 语音识别
        public async Task<List<SubtitleItem>> RecognizeSpeechAsync(string audioPath, string lang = "en")
        {
            var modelPath = await DownloadModelAsync(modelType, modelDirectory);

            using var whisperFactory = WhisperFactory.FromPath(modelPath);

            using var processor = whisperFactory.CreateBuilder()
                .WithLanguage(lang)
                .Build();

            using var fileStream = File.OpenRead(audioPath);
            var results = new List<SubtitleItem>();

            int seq = 0;
            await foreach (var segment in processor.ProcessAsync(fileStream))
            {
                var subtitleItem = new SubtitleItem()
                {
                    SequenceNo = ++seq,
                    Start = segment.Start,
                    End = segment.End,
                    Text = segment.Text.Trim()
                };
                results.Add(subtitleItem);
                logger.LogDebug($"生成字幕条目: {subtitleItem}");
            }

            // 确保最后一个字幕的结束时间正确
            var lastSubtitleItem = results.Last();
            if (lastSubtitleItem.End <= lastSubtitleItem.Start)
            {
                lastSubtitleItem.End = await GetAudioDurationAsync(audioPath);
                logger.LogInformation($"修复最后一条字幕结束时间: {lastSubtitleItem.ToString()}");
            }
            return results;
        }

        // 获取音视频时长
        public async Task<TimeSpan> GetAudioDurationAsync(string audioPath)
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffprobe",
                    Arguments = $"-v error -show_entries format=duration -of default=noprint_wrappers=1:nokey=1 {audioPath}",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                }
            };

            var taskCompletionSource = new TaskCompletionSource<string?>();

            process.EnableRaisingEvents = true;
            process.Exited += (sender, e) => process.Kill();
            process.OutputDataReceived += (sender, e) =>
            {
                var data = e.Data;
                taskCompletionSource.SetResult(data);
            };

            process.Start();
            process.BeginOutputReadLine();
            if (!double.TryParse(await taskCompletionSource.Task, out double seconds))
            {
                return TimeSpan.Zero;
            }
            return TimeSpan.FromSeconds(seconds);
        }

        // 中文字幕语音合成
        // edge-srt-to-speech --voice "zh-CN-XiaoxiaoNeural" "demo-zh.srt" "demo-zh.mp3"
        public async Task<string> SrtDubbingAsync(string srtPath, string outputPath, string voice = "zh-CN-XiaoxiaoNeural")
        {
            var processInfo = new ProcessStartInfo
            {
                FileName = "edge-srt-to-speech",
                Arguments = $" --voice \"{voice}\" \"{srtPath}\" \"{outputPath}\"",
                UseShellExecute = false,
                CreateNoWindow = false
            };
            await ProcessUtil.ExecuteAsync(processInfo);
            return outputPath;
        }

        private async Task<string> DownloadModelAsync(GgmlType modelType, string modelDirectory)
        {
            var modelName = GetModelName(modelType);
            var modelPath = Path.Combine(modelDirectory, modelName);
            logger.LogInformation($"使用语音识别模型: {modelPath}");

            if (!File.Exists(modelPath))
            {
                logger.LogInformation($"下载语音识别模型: {modelPath}");
                var whisperGgmlDownloader = new WhisperGgmlDownloader(new HttpClient());
                using var modelStream = await whisperGgmlDownloader.GetGgmlModelAsync(modelType);
                using var fileStream = File.Create(modelPath);
                await modelStream.CopyToAsync(fileStream);
            }

            return modelPath;
        }

        private static string GetModelName(GgmlType type)
        {
            var baseName = type switch
            {
                GgmlType.Tiny => "ggml-tiny",
                GgmlType.TinyEn => "ggml-tiny.en",
                GgmlType.Base => "ggml-base",
                GgmlType.BaseEn => "ggml-base.en",
                GgmlType.Small => "ggml-small",
                GgmlType.SmallEn => "ggml-small.en",
                GgmlType.Medium => "ggml-medium",
                GgmlType.MediumEn => "ggml-medium.en",
                GgmlType.LargeV1 => "ggml-large-v1",
                GgmlType.LargeV2 => "ggml-large-v2",
                GgmlType.LargeV3 => "ggml-large-v3",
                GgmlType.LargeV3Turbo => "ggml-large-v3-turbo",
                _ => throw new ArgumentOutOfRangeException("type", type, null),
            };
            return $"{baseName}.bin";
        }
    }
}
