
using System.Text.RegularExpressions;

namespace VideoTrans.Translators
{
    public class FilePathHelper
    {
        public const string FilePrefixPattern = "^(?<prefix>\\d+)[\\.\\-_\\s]+.*$";
        public const string FileBaseNamePattern = "^(?<basename>.*?)\\-[\\d\\w]{2,3}\\..*$";

        private readonly string rootDir;
        private readonly string basename;

        public static Func<string, string> DirPath = filePath => Path.GetDirectoryName(filePath) ?? "";
        public static Func<string, string> BaseName = filepath =>
        {
            var filename = Path.GetFileName(filepath);

            // 以文件名数字前缀作为 basename
            var prefixRegex = new Regex(FilePrefixPattern);
            if (prefixRegex.IsMatch(filename))
            {
                return prefixRegex.Match(filename).Groups["prefix"].Value;
            }

            // 以消除中间文件名标识后的名称作为 basename
            var basenameRegex = new Regex(FileBaseNamePattern);
            if (basenameRegex.IsMatch(filename))
            {
                return basenameRegex.Match(filename).Groups["basename"].Value;
            }

            // 以上不满足时，以无后缀文件名称作为 basename
            return Path.GetFileNameWithoutExtension(filename);
        };
        public static Func<string, string> ExtName = Path.GetExtension;

        public FilePathHelper(string rootDir, string basename)
        {
            this.rootDir = rootDir;
            this.basename = basename;
        }

        public string Name_NoAudioVideo()
        {
            return $"{basename}-na.mp4";
        }

        public string Name_WavAudioWithLang(string lang)
        {
            return $"{basename}-{lang}.wav";
        }

        public string Name_SrtWithLang(string lang)
        {
            return $"{basename}-{lang}.srt";
        }

        public string Name_Mp3AudioWithLang(string lang)
        {
            return $"{basename}-{lang}.mp3";
        }

        public string Name_Mp4VideoWithLang(string lang)
        {
            return $"{basename}-{lang}.mp4";
        }

        public string Path_NoAudioVideo()
        {
            return Path.Combine(rootDir, Name_NoAudioVideo());
        }

        public string Path_WavAudioWithLang(string lang)
        {
            return Path.Combine(rootDir, Name_WavAudioWithLang(lang));
        }

        public string Path_SrtWithLang(string lang)
        {
            return Path.Combine(rootDir, Name_SrtWithLang(lang));
        }

        public string Path_Mp3AudioWithLang(string lang)
        {
            return Path.Combine(rootDir, Name_Mp3AudioWithLang(lang));
        }

        public string Path_Mp4VideoWithLang(string lang)
        {
            return Path.Combine(rootDir, Name_Mp4VideoWithLang(lang));
        }

    }
}
