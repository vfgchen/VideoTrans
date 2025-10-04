
namespace VideoTrans.App
{
    public interface IApplication
    {
        void Dispose();

        Task<string> TranslateAsync(string input);
    }

}