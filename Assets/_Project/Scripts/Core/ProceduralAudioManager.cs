using UnityEngine;

namespace LifeAsMahasiswa.Core
{
    public class ProceduralAudioManager : MonoBehaviour
    {
        public bool SfxEnabled = true;

        private AudioSource _source;
        private AudioClip _clickClip;
        private AudioClip _coinClip;
        private AudioClip _successClip;
        private AudioClip _errorClip;
        private AudioClip _doorClip;
        private AudioClip _sleepClip;
        private AudioClip _bellClip;
        private AudioClip _motorClip;

        private void Awake()
        {
            _source = gameObject.GetComponent<AudioSource>();
            if (_source == null) _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;

            _clickClip = BuildToneClip("sfx_click", 0.05f, 640f, 440f, 0.25f, false);
            _coinClip = BuildTwoToneClip("sfx_coin", 880f, 1175f, 0.08f, 0.14f, 0.30f);
            _successClip = BuildArpeggioClip("sfx_success", new float[] { 523f, 659f, 784f }, 0.08f, 0.28f);
            _errorClip = BuildToneClip("sfx_error", 0.22f, 220f, 150f, 0.32f, true);
            _doorClip = BuildToneClip("sfx_door", 0.16f, 220f, 110f, 0.30f, true);
            _sleepClip = BuildTwoToneClip("sfx_sleep", 440f, 330f, 0.18f, 0.25f, 0.22f);
            _bellClip = BuildToneClip("sfx_bell", 0.45f, 987.7f, 987.7f, 0.26f, false);
            _motorClip = BuildToneClip("sfx_motor", 0.35f, 120f, 240f, 0.30f, true);
        }

        public void PlayClick() { Play(_clickClip); }
        public void PlayCoin() { Play(_coinClip); }
        public void PlaySuccess() { Play(_successClip); }
        public void PlayError() { Play(_errorClip); }
        public void PlayDoor() { Play(_doorClip); }
        public void PlaySleep() { Play(_sleepClip); }
        public void PlayBell() { Play(_bellClip); }
        public void PlayMotor() { Play(_motorClip); }

        private void Play(AudioClip clip)
        {
            if (!SfxEnabled || clip == null || _source == null) return;
            _source.PlayOneShot(clip);
        }

        private static AudioClip BuildToneClip(string name, float duration, float freqStart, float freqEnd, float volume, bool sawLike)
        {
            int sampleRate = 22050;
            int samples = Mathf.Max(128, Mathf.RoundToInt(sampleRate * duration));
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(freqStart, freqEnd, t);
                phase += (2f * Mathf.PI * freq) / sampleRate;
                float env = 1f - t;
                float wave = sawLike ? (((phase / Mathf.PI) % 2f) - 1f) * 0.5f : Mathf.Sin(phase);
                data[i] = wave * env * volume;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildTwoToneClip(string name, float f1, float f2, float splitDur, float totalDur, float volume)
        {
            int sampleRate = 22050;
            int samples = Mathf.Max(128, Mathf.RoundToInt(sampleRate * totalDur));
            int splitSample = Mathf.RoundToInt(sampleRate * splitDur);
            float[] data = new float[samples];
            float phase = 0f;

            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = i < splitSample ? f1 : f2;
                phase += (2f * Mathf.PI * freq) / sampleRate;
                float env = 1f - t;
                data[i] = Mathf.Sin(phase) * env * volume;
            }

            AudioClip clip = AudioClip.Create(name, samples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildArpeggioClip(string name, float[] freqs, float noteDur, float volume)
        {
            int sampleRate = 22050;
            int noteSamples = Mathf.RoundToInt(sampleRate * noteDur);
            int totalSamples = noteSamples * freqs.Length;
            float[] data = new float[totalSamples];

            for (int n = 0; n < freqs.Length; n++)
            {
                float phase = 0f;
                for (int i = 0; i < noteSamples; i++)
                {
                    float localT = (float)i / noteSamples;
                    phase += (2f * Mathf.PI * freqs[n]) / sampleRate;
                    float env = 1f - localT;
                    data[n * noteSamples + i] = Mathf.Sin(phase) * env * volume;
                }
            }

            AudioClip clip = AudioClip.Create(name, totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
