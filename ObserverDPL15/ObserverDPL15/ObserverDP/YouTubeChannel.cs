using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObserverDP
{
    internal class YouTubeChannel
    {
        private List<IObserver> subscribers = new();

        public void Subscribe(IObserver observer)
        {
            subscribers.Add(observer);
        }

        public void UploadVideo(string video)
        {
            Console.WriteLine("\nNew Video: " + video);

            foreach (var subscriber in subscribers)
            {
                subscriber.Update(video);
            }
        }
        }
}
