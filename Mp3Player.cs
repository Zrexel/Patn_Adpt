using System;

namespace AdapterPatternDemo
{
    public class Mp3Player : IMediaPlayer
    {
        public void Play(string fileName)
        {
            Console.WriteLine($"[MP3] Відтворення MP3 файлу: {fileName}");
        }
    }
}