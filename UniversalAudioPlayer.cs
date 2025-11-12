using System;
using System.IO;
using System.Collections.Generic;

namespace AdapterPatternDemo
{
    public class UniversalAudioPlayer
    {
        private Dictionary<string, IMediaPlayer> _playerStrategies = new Dictionary<string, IMediaPlayer>();

        public void RegisterFormat(string extension, IMediaPlayer player)
        {
            string ext = extension.ToLower();
            if (!_playerStrategies.ContainsKey(ext))
            {
                _playerStrategies.Add(ext, player);
                Console.WriteLine($"[System] Формат {ext} зареєстровано.");
            }
        }

        public void Play(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLower();

            if (_playerStrategies.TryGetValue(extension, out IMediaPlayer player))
            {
                player.Play(fileName);
            }
            else
            {
                Console.WriteLine($"[ERROR] Формат {extension} не підтримується.");
            }
        }
    }
}