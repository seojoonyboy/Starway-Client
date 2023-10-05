using System.Collections.Generic;
using Oboe.Clip;

namespace Snowballs.Client.Controller
{
    public class AndroidAudioController
    {
        private Dictionary<AudioController.Channel, List<OboeAudioClipPlayer>> audioPlayers;
    
        public void InitAudioSourcePool(AudioController.Channel channel, int poolSize)
        {
            if (this.audioPlayers == null)
            {
                this.audioPlayers = new Dictionary<AudioController.Channel, List<OboeAudioClipPlayer>>();
            }
    
            if (!this.audioPlayers.ContainsKey(channel))
            {
                this.audioPlayers.Add(channel, new List<OboeAudioClipPlayer>());   
            }
    
            for (int i = 0; i < poolSize; i++)
            {
                OboeAudioClipPlayer audioClipPlayer = new OboeAudioClipPlayer(null);
                audioClipPlayer.Volume = 1.0f;
                this.audioPlayers[channel].Add(audioClipPlayer);
            }
        }
    
        public void ClearAudioSourcePool()
        {
            if (this.audioPlayers != null) this.audioPlayers.Clear();
        }
    
        public void NormalizeSounds(AudioController.Channel channel)
        {
            if(!this.audioPlayers.ContainsKey(channel)) return;
            
            var targetAudioClipPlayerList = this.audioPlayers[channel];
            int playingCount = targetAudioClipPlayerList
                .FindAll(x => x.OboeAudioClip != null && x.Playing).Count;
            float targetVolume = 1.0f - ((playingCount - 1) * 0.15f);
            
            foreach (OboeAudioClipPlayer audioClipPlayer in targetAudioClipPlayerList)
            {
                audioClipPlayer.Volume = targetVolume;
            }
        }
    
        public OboeAudioClip GetAvailableAudioClip(AudioController.Channel channel)
        {
            if (this.audioPlayers == null) return null;
            return this.audioPlayers[channel].Find(x => x.OboeAudioClip == null).OboeAudioClip;
        }
    
        public void MuteSoundEffect(AudioController.Channel channel)
        {
            if(this.audioPlayers == null) return;
        }
    }
}

