using System;
using AdapterPatternDemo.Adapters;
using AdapterPatternDemo.ExternalPlayers;

namespace AdapterPatternDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            UniversalAudioPlayer player = new UniversalAudioPlayer();

            Console.WriteLine("--- Реєстрація плеєрів ---");

            player.RegisterFormat(".mp3", new Mp3Player());

            player.RegisterFormat(".flac", new FlacAdapter(new AdvancedFlacPlayer()));
            player.RegisterFormat(".aac", new AacAdapter(new AdvancedAacPlayer()));

            Console.WriteLine("\n--- Тестування початкових форматів ---");
            player.Play("song.mp3");
            player.Play("track.flac");
            player.Play("sound.aac");
            player.Play("movie.wav");

            Console.WriteLine("\n--- БОНУС: Додаємо OGG ---");
            player.RegisterFormat(".ogg", new OggAdapter(new AdvancedOggPlayer()));

            player.Play("new_music.ogg");

            player.Play("old_track.flac");
        }
    }
}