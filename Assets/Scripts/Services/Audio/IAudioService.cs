using System.Threading;
using Cysharp.Threading.Tasks;

namespace Services.Audio
{
    public interface IAudioService
    {
        UniTask PlayVoiceAsync(string key, CancellationToken cancellationToken = default);

        void PlayVoice(string key);

        void StopVoice();
    }
}
