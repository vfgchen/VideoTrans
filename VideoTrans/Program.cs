using VideoTrans.App;
using VideoTrans.Contract;
using VideoTrans.Translators;

var builder = new ApplicationBuilder().RegisterServices();
var application = builder.BuildApplication(TranslateType.VideoAndAudioSplit, new TranslateConfig
{
    FromLang = "en",
    ToLang = "zh",
    OutputDirectory = ".",
    Basename = "",
});

var videoPath = Path.Combine("D:/output", "demo.mp4");
var result = await application.TranslateAsync(videoPath);
Console.WriteLine(result);

//var rootDir = @"E:\Download\D365FO_Training\Udemy_PL100_Microsoft Power Platform Apps Maker\output";
//var files = Directory.EnumerateFiles(rootDir).Where(item => item.EndsWith("-zh.mp3"));
//int start = 1;
//int end = Math.Min(200, files.Count());
//for (int i = start; i <= end; i++)
//{
//    var result = await application.TranslateAsync(files.ElementAt(i - 1));
//    Console.WriteLine(result);
//}

