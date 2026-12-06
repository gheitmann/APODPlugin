using System;
using System.Drawing;
using System.Threading;

namespace APODPlugin
{
    internal static class TestAPOD
    {
        private static int Main(string[] args)
        {
            string feedUrl = args.Length > 0 ? args[0] : null;
            APODDownloader downloader = string.IsNullOrEmpty(feedUrl)
                ? new APODDownloader()
                : new APODDownloader(feedUrl);
            try
            {
                ManualResetEvent done = new ManualResetEvent(false);
                Exception error = null;
                string title = null;
                string info = null;
                int width = 0;
                int height = 0;

                downloader.onDownloadComplete += delegate(object sender, downloadCompleteEventArgs e)
                {
                    title = e.titlestring;
                    info = e.infostring;
                    using (Bitmap bitmap = new Bitmap(e.bitmap))
                    {
                        width = bitmap.Width;
                        height = bitmap.Height;
                    }
                    done.Set();
                };
                downloader.onDownloadError += delegate(object sender, downloadErrorEventArgs e)
                {
                    error = e.downloadException;
                    done.Set();
                };
                downloader.onDownloadNoImageFound += delegate { done.Set(); };

                bool started = downloader.GetImage(0, directions.LEFT);
                if (!started)
                {
                    Console.Error.WriteLine("GetImage returned false.");
                    return 2;
                }
                if (!done.WaitOne(TimeSpan.FromSeconds(60)))
                {
                    Console.Error.WriteLine("Timed out waiting for the APOD image.");
                    return 3;
                }
                if (error != null)
                {
                    Console.Error.WriteLine("Download error: " + error);
                    return 4;
                }
                if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(info) || width <= 0 || height <= 0)
                {
                    Console.Error.WriteLine("Incomplete result.");
                    return 5;
                }
                Console.WriteLine("TITLE: " + title);
                Console.WriteLine("IMAGE: " + width + "x" + height);
                Console.WriteLine("INFO: " + info.Substring(0, Math.Min(120, info.Length)));
                return 0;
            }
            finally
            {
                downloader.Dispose();
            }
        }
    }
}
