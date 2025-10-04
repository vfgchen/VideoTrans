using Microsoft.Extensions.DependencyInjection;
using VideoTrans.Contract;
using VideoTrans.Translators;

namespace VideoTrans.App
{
    public class Application : IDisposable, IApplication
    {
        private readonly TranslateType translateType;
        private readonly IServiceProvider serviceProvider;
        private readonly TranslateConfig translateConfig;

        public Application(
            TranslateType translateType,
            IServiceProvider serviceProvider,
            TranslateConfig translateConfig)
        {
            this.translateType = translateType;
            this.serviceProvider = serviceProvider;
            this.translateConfig = translateConfig;
        }

        public void Dispose()
        {
            if (serviceProvider != null)
            {
                (serviceProvider as ServiceProvider)?.Dispose();
            }
        }

        public async Task<string> TranslateAsync(string input)
        {
            // 创建翻译上下文环境
            var context = CreateTranslateContext(input);

            Type? translatorType = translateType.GetTranslatorType();
            if (translatorType == null)
                throw new TranslateException($"没有指定 {translateType} 类型翻译器");

            var mediaTranslator = serviceProvider.GetService(translatorType) as IMediaTranslator<string>;
            if (mediaTranslator == null)
                throw new TranslateException($"没有注册 {translatorType} 类型的翻译器");

            // 执行翻译
            return await mediaTranslator.TranslateAsync(input, context);
        }

        private TranslateContext CreateTranslateContext(string input)
        {
            TranslateContext context = new TranslateContext
            {
                TranslateType = translateType,
                Input = input,
                FromLang = translateConfig.FromLang,
                ToLang = translateConfig.ToLang,
                OutputDirectory = translateConfig.OutputDirectory,
                Basename = translateConfig.Basename,
            };

            // 非文本翻译需要文件路径助手
            if (TranslateType.TextTranslate != translateType)
            {
                // 确定文件最终的输出路径
                var dirPath = Path.IsPathRooted(context.OutputDirectory)
                    ? context.OutputDirectory
                    : Path.Combine(FilePathHelper.DirPath(input), context.OutputDirectory);
                if (!Directory.Exists(dirPath))
                    Directory.CreateDirectory(dirPath);

                // 翻译过程中文件的基础名称
                var basename = string.IsNullOrWhiteSpace(context.Basename)
                    ? FilePathHelper.BaseName(input)
                    : context.Basename;

                // 设置文件助手辅助在执行过程中确定中间文件命名
                context.FilePathHelper = new FilePathHelper(dirPath, basename);
            }

            return context;
        }
    }
}
