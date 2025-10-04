namespace VideoTrans.Contract
{
    public class TranslateException : Exception
    {
        public TranslateException(string message) : base(message) { }

        public TranslateException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
