using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VideoTrans.Contract;
using VideoTrans.Logging;
using VideoTrans.Translators;
using VideoTrans.Processors;

namespace VideoTrans.App
{
    public class ApplicationBuilder
    {
        public const string DEFAULT_CONFIG_FILE = "appsettings.json";
        public IConfiguration Configuration { get; init; }
        public IServiceCollection Services { get; init; }

        public ApplicationBuilder()
        {
            Configuration = new ConfigurationBuilder()
                .AddJsonFile(DEFAULT_CONFIG_FILE)
                .Build();
            Services = new ServiceCollection();
            Services.AddSingleton(Configuration);
        }

        public ApplicationBuilder RegisterServices()
        {
            Services.AddScoped<HttpClient>();
            
            Services.AddScoped<IVideoProcessor, VideoProcessor>();
            Services.AddScoped<IAudioProcessor, AudioProcessor>();
            Services.AddScoped<ISubtitleProcessor, SubtitleProcessor>();
            Services.AddScoped<ISubtitleParser, SrtSubtitleParser>();

            Services.AddScoped<ITextTranslator, GoogleTextTranslator>();
            Services.AddScoped<ISubtitleTranslator, SubtitleTranslator>();
            Services.AddScoped<IAudioTranslator, AudioTranslator>();
            Services.AddScoped<IVideoTranslator, VideoTranslator>();

            Services.AddScoped<IVideoToNoAudioTranslator, VideoToNoAudioTranslator>();
            Services.AddScoped<IVideoToWavAudioTranslator, VideoToWavAudioTranslator>();
            Services.AddScoped<IVideoToMp3AudioTranslator, VideoToMp3AudioTranslator>();
            Services.AddScoped<IWavAudioToFromLangSrtTranslator, WavAudioToFromLangSrtTranslator>();
            Services.AddScoped<IToLangSrtToAudioTranslator, ToLangSrtToAudioTranslator>();
            Services.AddScoped<IVideoAudioSrtsMergeTranslator, VideoAudioSrtsMergeTranslator>();

            Services.AddScoped<IVideoAndAudioSplitTranslator, VideoAndAudioSplitTranslator>();
            Services.AddScoped<IVideoToFromLangSrtTranslator, VideoToFromLangSrtTranslator>();
            Services.AddScoped<IVideoToToLangSrtTranslator, VideoToToLangSrtTranslator>();

            // 配置 Serilog
            Services.AddSerilogLogging(Configuration);
            return this;
        }

        public IApplication BuildApplication(TranslateType translateType, TranslateConfig translateConfig)
        {
            var serviceProvider = Services.BuildServiceProvider();
            return new Application(translateType, serviceProvider, translateConfig);
        }

    }

}
