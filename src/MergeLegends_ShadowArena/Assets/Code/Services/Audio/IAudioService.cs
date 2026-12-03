using Code.StaticData;

namespace Code.Services.Audio
{
    public interface IAudioService
    {
        bool IsMuted { get; }
        void PlaySound(GameSoundTypeId gameSoundTypeId);
        void SetMute(bool muted);
    }
}