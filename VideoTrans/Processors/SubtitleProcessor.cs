using VideoTrans.Contract;

namespace VideoTrans.Processors
{
    public class SubtitleProcessor : ISubtitleProcessor
    {
        public async Task<string> WriteSubtitleAsync(List<SubtitleItem> subtitleItems, string outputPath)
        {
            var content = string.Join("", subtitleItems.Select(item => SubtitleItem.Format(item)));
            await File.WriteAllTextAsync(outputPath, content);
            return outputPath;
        }
    }
}
