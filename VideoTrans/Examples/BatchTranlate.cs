using VideoTrans.App;
using VideoTrans.Contract;
using VideoTrans.Translators;

namespace VideoTrans.Examples
{
    public static class BatchTranlate
    {
        public async static Task Run()
        {
            var builder = new ApplicationBuilder().RegisterServices();
            var application = builder.BuildApplication(TranslateType.VideoAudioSrtsMerge, new TranslateConfig
            {
                FromLang = "en",
                ToLang = "zh",
                OutputDirectory = "",
                Basename = "",
            });


            var rootDir = @"E:\Download\D365FO_Training\Udemy_PL400_Microsoft Power Platform Developer 2025-5\output";
            var files = Directory.EnumerateFiles(rootDir).Where(item => item.EndsWith("-zh.mp3"));
            int start = 1;
            int end = Math.Min(200, files.Count());
            for (int i = start; i <= end; i++)
            {
                var result = await application.TranslateAsync(files.ElementAt(i - 1));
                Console.WriteLine(result);
            }

        }
    }
}
