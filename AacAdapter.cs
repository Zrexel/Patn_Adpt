using AdapterPatternDemo.ExternalPlayers;

namespace AdapterPatternDemo.Adapters
{
    public class AacAdapter : IMediaPlayer
    {
        private readonly AdvancedAacPlayer _aacPlayer;

        public AacAdapter(AdvancedAacPlayer aacPlayer)
        {
            _aacPlayer = aacPlayer;
        }

        public void Play(string fileName)
        {
            _aacPlayer.StartAacTrack(fileName);
        }
    }
}