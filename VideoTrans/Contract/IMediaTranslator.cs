
namespace VideoTrans.Contract
{

    public interface IMediaTranslator<T>
    {
        Task<T> TranslateAsync(T mediaPath, TranslateContext context);
    }

}
