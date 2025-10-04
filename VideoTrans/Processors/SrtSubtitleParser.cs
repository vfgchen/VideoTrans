using System.Text;
using VideoTrans.Contract;

namespace VideoTrans.Processors
{
    // Srt字幕解析器
    public class SrtSubtitleParser : ISubtitleParser
    {
        public List<SubtitleItem> ParseSubtitle(string srtFilePath)
        {
            var subtitles = new List<SubtitleItem>();

            if (!File.Exists(srtFilePath))
                throw new FileNotFoundException($"SRT文件不存在: {srtFilePath}");

            var lines = File.ReadAllLines(srtFilePath);
            var currentItem = new SubtitleItem();
            var textBuilder = new StringBuilder();
            var state = ParserState.LookingForSequence;

            foreach (var line in lines)
            {
                switch (state)
                {
                    case ParserState.LookingForSequence:
                        if (int.TryParse(line.Trim(), out int sequence))
                        {
                            currentItem = new SubtitleItem { SequenceNo = sequence };
                            state = ParserState.LookingForTimecode;
                        }
                        break;

                    case ParserState.LookingForTimecode:
                        if (TryParseTimecode(line, out var startTime, out var endTime))
                        {
                            currentItem.Start = startTime;
                            currentItem.End = endTime;
                            state = ParserState.ReadingText;
                        }
                        break;

                    case ParserState.ReadingText:
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            // 空行表示当前字幕项结束
                            currentItem.Text = textBuilder.ToString().Trim();
                            subtitles.Add(currentItem);
                            textBuilder.Clear();
                            state = ParserState.LookingForSequence;
                        }
                        else
                        {
                            textBuilder.AppendLine(line.Trim());
                        }
                        break;
                }
            }

            // 处理最后一个字幕项（如果文件不以空行结束）
            if (state == ParserState.ReadingText && textBuilder.Length > 0)
            {
                currentItem.Text = textBuilder.ToString().Trim();
                subtitles.Add(currentItem);
            }

            return subtitles;
        }

        private bool TryParseTimecode(string line, out TimeSpan startTime, out TimeSpan endTime)
        {
            startTime = TimeSpan.Zero;
            endTime = TimeSpan.Zero;

            // SRT 时间码格式: 00:00:01,000 --> 00:00:03,000
            var parts = line.Split(new[] { "-->", "->", " - " }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) return false;

            try
            {
                startTime = ParseSrtTime(parts[0].Trim());
                endTime = ParseSrtTime(parts[1].Trim());
                return true;
            }
            catch
            {
                return false;
            }
        }

        private TimeSpan ParseSrtTime(string timeString)
        {
            // 处理逗号和点两种分隔符
            timeString = timeString.Replace(',', '.');

            // 格式: HH:mm:ss.fff 或 HH:mm:ss,fff
            if (TimeSpan.TryParse(timeString, out var result))
            {
                return result;
            }

            // 尝试手动解析
            var timeParts = timeString.Split(':', '.');
            if (timeParts.Length >= 3)
            {
                var hours = int.Parse(timeParts[0]);
                var minutes = int.Parse(timeParts[1]);
                var seconds = int.Parse(timeParts[2]);
                var milliseconds = timeParts.Length > 3 ? int.Parse(timeParts[3]) : 0;

                return new TimeSpan(0, hours, minutes, seconds, milliseconds);
            }

            throw new FormatException($"无法解析时间格式: {timeString}");
        }

        private enum ParserState
        {
            LookingForSequence,
            LookingForTimecode,
            ReadingText
        }
    }
}
