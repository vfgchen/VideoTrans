namespace VideoTrans.Contract
{
    public record SubtitleItem()
    {
        public const string SubtitleTimeFormat = @"hh\:mm\:ss\,fff";

        public int SequenceNo { get; set; }
        public TimeSpan Start { get; set; }
        public TimeSpan End { get; set; }
        public string Text { get; set; } = string.Empty;

        public override string ToString()
        {
            return Format(this);
        }

        public static string Format(SubtitleItem subtitleItem, string timeFormat = SubtitleTimeFormat)
        {
            var seq = subtitleItem.SequenceNo;
            var start = subtitleItem.Start.ToString(timeFormat);
            var end = subtitleItem.End.ToString(timeFormat);
            var text = subtitleItem.Text;
            return $"{seq}\r\n{start} --> {end}\r\n{text}\r\n\r\n";
        }
    }
}
