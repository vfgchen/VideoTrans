using VideoTrans.App;
using VideoTrans.Contract;
using VideoTrans.Translators;

var builder = new ApplicationBuilder().RegisterServices();
var application = builder.BuildApplication(TranslateType.VideoToMp3Audio, new TranslateConfig
{
    FromLang = "en",
    ToLang = "zh",
    OutputDirectory = "output",
    Basename = "",
});


var rootDir = @"E:\Download\D365FO_Training\Udemy_PL400_Microsoft Power Platform Developer 2025-5";
var files = Directory.EnumerateFiles(rootDir).Where(item => item.EndsWith(".mp4"));
int start = 1;
int end = Math.Min(200, files.Count());
for (int i = start; i <= end; i++)
{
    var result = await application.TranslateAsync(files.ElementAt(i - 1));
    Console.WriteLine(result);
}

