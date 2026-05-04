namespace BuhlerInterview.GeolocationSF.Logging
{
    public class FileLoggerProvider : ILoggerProvider
    {
        private readonly string _filePath;

        public FileLoggerProvider(string filePath)
        {
            _filePath = filePath;
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
        }

        public ILogger CreateLogger(string categoryName) => new FileLogger(categoryName, _filePath);

        public void Dispose() { }
    }
}
