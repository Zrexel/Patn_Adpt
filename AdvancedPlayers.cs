using System;

namespace AdapterPatternDemo.ExternalPlayers
{
    public class AdvancedFlacPlayer
    {
        public void LoadAndPlayFlac(string file)
        {
            Console.WriteLine($"[AdvancedFLAC] Відтворення FLAC файлу: {file}");
        }
    }

    public class AdvancedAacPlayer
    {
        public void StartAacTrack(string name)
        {
            Console.WriteLine($"[AdvancedAAC] Старт AAC треку: {name}");
        }
    }

    public class AdvancedOggPlayer
    {
        public void PlayOggStream(string filePath)
        {
            Console.WriteLine($"[AdvancedOGG] Стрімінг OGG: {filePath}");
        }
    }
}