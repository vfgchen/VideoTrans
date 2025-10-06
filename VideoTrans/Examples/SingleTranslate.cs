using VideoTrans.App;
using VideoTrans.Contract;
using VideoTrans.Translators;

namespace VideoTrans.Examples
{
    public static class SingleTranslate
    {
        public async static Task Run()
        {
            var builder = new ApplicationBuilder().RegisterServices();
            var application = builder.BuildApplication(TranslateType.VideoToFromLangSrt, new TranslateConfig
            {
                FromLang = "en",
                ToLang = "zh",
                OutputDirectory = ".",
                Basename = "",
            });

            var input = Path.Combine("D:/output", "001-en.mp4");

            var result = await application.TranslateAsync(input);
            Console.WriteLine(result);
        }
    }
}
