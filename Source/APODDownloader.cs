using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace APODPlugin
{
    class APODDownloader
    {
        private const string FeedURL = "https://science.nasa.gov/feed/apod-basic/";
        private const string ApodNamespace = "https://science.nasa.gov/apod/";

        internal event downloadErrorEvent onDownloadError;
        internal event downloadCompleteEvent onDownloadComplete;
        internal event downloadNoImageFound onDownloadNoImageFound;
        public delegate void downloadErrorEvent(object sender, downloadErrorEventArgs e);
        public delegate void downloadCompleteEvent(object sender, downloadCompleteEventArgs e);
        public delegate void downloadNoImageFound(object sender, downloadNoImageEventArgs e);

        private readonly WebClient client;
        private readonly string feedUrl;
        private WebClient imageClient;
        private readonly List<ApodItem> items = new List<ApodItem>();
        private bool feedLoaded;
        private int currentStep;
        private directions direction;
        private string information;
        private string title;

        internal APODDownloader() : this(FeedURL)
        {
        }

        internal APODDownloader(string feedUrl)
        {
            this.feedUrl = feedUrl;
            client = new WebClient();
            client.Headers.Add("user-agent", "APODPlugin/1.5 (MediaPortal)");
        }

        internal void Dispose()
        {
            client.Dispose();
            if (imageClient != null)
            {
                imageClient.Dispose();
            }
        }

        internal bool GetImage(int step, directions d)
        {
            try
            {
                direction = d;
                currentStep = step;
                EnsureFeed();

                if (step < 0 || step >= items.Count)
                {
                    return false;
                }

                ApodItem item = items[step];
                information = item.Explanation;
                title = item.Title;
                downloadImage(item.ImageUrl);
                return true;
            }
            catch (Exception ex)
            {
                onDownloadError(this, new downloadErrorEventArgs(ex));
                return false;
            }
        }

        private void EnsureFeed()
        {
            if (feedLoaded)
            {
                return;
            }

            string xml = client.DownloadString(feedUrl);
            XDocument document = XDocument.Parse(xml);
            XNamespace apod = ApodNamespace;

            foreach (XElement item in document.Descendants("item"))
            {
                string imageUrl = (string)item.Element(apod + "hdurl");
                if (string.IsNullOrEmpty(imageUrl))
                {
                    continue;
                }

                string itemTitle = (string)item.Element("title");
                string explanation = (string)item.Element(apod + "explanation");
                items.Add(new ApodItem
                {
                    Title = string.IsNullOrEmpty(itemTitle) ? "Untitled" : WebUtility.HtmlDecode(itemTitle).Trim(),
                    ImageUrl = WebUtility.HtmlDecode(imageUrl).Trim(),
                    Explanation = CleanText(explanation)
                });
            }

            if (items.Count == 0)
            {
                throw new InvalidOperationException("The NASA APOD feed contains no images.");
            }

            feedLoaded = true;
        }

        private void downloadImage(string imageUrl)
        {
            imageClient = new WebClient();
            imageClient.Headers.Add("user-agent", "APODPlugin/1.5 (MediaPortal)");
            imageClient.OpenReadCompleted += new OpenReadCompletedEventHandler(imageReadComplete);
            imageClient.OpenReadAsync(new Uri(imageUrl));
        }

        private void imageReadComplete(object sender, OpenReadCompletedEventArgs args)
        {
            if (args.Error != null)
            {
                onDownloadError(this, new downloadErrorEventArgs(args.Error));
                return;
            }

            try
            {
                using (Stream resultStream = args.Result)
                {
                    Image bitmap = Bitmap.FromStream(resultStream);
                    resultStream.Close();
                    imageClient.Dispose();
                    onDownloadComplete(this, new downloadCompleteEventArgs(bitmap, information, title));
                }
            }
            catch (Exception ex)
            {
                onDownloadError(this, new downloadErrorEventArgs(ex));
            }
        }

        private static string CleanText(string source)
        {
            if (string.IsNullOrEmpty(source))
            {
                return "No information found!";
            }

            string text = WebUtility.HtmlDecode(StripTagsCharArray(source));
            text = Regex.Replace(text, @"\s+", " ").Trim();
            return string.IsNullOrEmpty(text) ? "No information found!" : text;
        }

        public static string StripTagsCharArray(string source)
        {
            char[] array = new char[source.Length];
            int arrayIndex = 0;
            bool inside = false;

            for (int i = 0; i < source.Length; i++)
            {
                char let = source[i];
                if (let == '<')
                {
                    inside = true;
                    continue;
                }
                if (let == '>')
                {
                    inside = false;
                    continue;
                }
                if (!inside)
                {
                    array[arrayIndex] = let;
                    arrayIndex++;
                }
            }
            return new string(array, 0, arrayIndex);
        }

        private sealed class ApodItem
        {
            internal string Title;
            internal string ImageUrl;
            internal string Explanation;
        }
    }

    internal class downloadErrorEventArgs : EventArgs
    {
        internal Exception downloadException;
        internal downloadErrorEventArgs(Exception ex)
        {
            downloadException = ex;
        }
    }

    internal class downloadCompleteEventArgs : EventArgs
    {
        internal Image bitmap;
        internal string infostring;
        internal string titlestring;
        internal downloadCompleteEventArgs(Image b, string info, string title)
        {
            bitmap = b;
            infostring = info;
            titlestring = title;
        }
    }

    internal class downloadNoImageEventArgs : EventArgs
    {
        internal directions scrollDirection;
        internal downloadNoImageEventArgs(directions d)
        {
            scrollDirection = d;
        }
    }
}
