using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace AtomicLinguisticSystem.Utils
{
    /// <summary>
    /// File I/O helper methods for .NET Framework compatibility
    /// </summary>
    public static class FileHelper
    {
        /// <summary>
        /// Asynchronously write all text to a file
        /// </summary>
        public static Task WriteAllTextAsync(string path, string contents)
        {
            return Task.Run(() => File.WriteAllText(path, contents));
        }

        /// <summary>
        /// Asynchronously write all text to a file with specific encoding
        /// </summary>
        public static Task WriteAllTextAsync(string path, string contents, Encoding encoding)
        {
            return Task.Run(() => File.WriteAllText(path, contents, encoding));
        }

        /// <summary>
        /// Asynchronously read all text from a file
        /// </summary>
        public static Task<string> ReadAllTextAsync(string path)
        {
            return Task.Run(() => File.ReadAllText(path));
        }

        /// <summary>
        /// Asynchronously read all text from a file with specific encoding
        /// </summary>
        public static Task<string> ReadAllTextAsync(string path, Encoding encoding)
        {
            return Task.Run(() => File.ReadAllText(path, encoding));
        }

        /// <summary>
        /// Asynchronously append all lines to a file
        /// </summary>
        public static Task AppendAllLinesAsync(string path, System.Collections.Generic.IEnumerable<string> contents)
        {
            return Task.Run(() => File.AppendAllLines(path, contents));
        }

        /// <summary>
        /// Asynchronously append all lines to a file with specific encoding
        /// </summary>
        public static Task AppendAllLinesAsync(string path, System.Collections.Generic.IEnumerable<string> contents, Encoding encoding)
        {
            return Task.Run(() => File.AppendAllLines(path, contents, encoding));
        }

        /// <summary>
        /// Asynchronously append text to a file
        /// </summary>
        public static Task AppendAllTextAsync(string path, string contents)
        {
            return Task.Run(() => File.AppendAllText(path, contents));
        }

        /// <summary>
        /// Asynchronously append text to a file with specific encoding
        /// </summary>
        public static Task AppendAllTextAsync(string path, string contents, Encoding encoding)
        {
            return Task.Run(() => File.AppendAllText(path, contents, encoding));
        }
    }
}