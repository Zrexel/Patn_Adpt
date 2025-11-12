using AdapterPatternDemo.ExternalPlayers;

namespace AdapterPatternDemo.Adapters
{
    public class OggAdapter : IMediaPlayer
    {
        private readonly AdvancedOggPlayer _oggPlayer;
        public OggAdapter(AdvancedOggPlayer oggPlayer)
        {
            _oggPlayer = oggPlayer;
        }

        public void Play(string fileName)
        {
            _oggPlayer.PlayOggStream(fileName);
        }
    }
}