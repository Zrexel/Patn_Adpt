using AdapterPatternDemo.ExternalPlayers;

namespace AdapterPatternDemo.Adapters
{
    public class FlacAdapter : IMediaPlayer
    {
        private readonly AdvancedFlacPlayer _flacPlayer;

        public FlacAdapter(AdvancedFlacPlayer flacPlayer)
        {
            _flacPlayer = flacPlayer;
        }

        public void Play(string fileName)
        {
            _flacPlayer.LoadAndPlayFlac(fileName);
        }
    }
}