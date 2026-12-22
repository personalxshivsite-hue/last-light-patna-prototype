using UnityEngine;

namespace LastLight
{
    public sealed partial class StationPrototype
    {
        private void BuildAudio()
        {
            ambience = gameObject.AddComponent<AudioSource>(); ambience.loop = true; ambience.playOnAwake = false;
            ambience.clip = CreateClip("Original drizzle and city bed", 3, 0); ambience.volume = .19f; ambience.Play();
            motor = gameObject.AddComponent<AudioSource>(); motor.loop = true; motor.playOnAwake = false;
            motor.clip = CreateClip("Original carriage tone", 2, 1); motor.volume = 0; motor.Play();
            cues = gameObject.AddComponent<AudioSource>(); cues.playOnAwake = false;
            cues.clip = CreateClip("Original platform chime", 1, 2); cues.volume = .20f;
        }
        private AudioClip CreateClip(string caption, int seconds, int kind)
        {
            const int sampleRate = 16000;
            var buffer = new float[seconds * sampleRate];
            var seeded = new System.Random(1971 + kind);
            float filtered = 0f;
            for (int x = 0; x < buffer.Length; ++x)
            {
                float t = x / (float)sampleRate;
                float white = 2f * (float)seeded.NextDouble() - 1f;
                filtered += .052f * (white - filtered);
                if (kind == 0)
                {
                    float m = .88f + .12f * Mathf.Sin(t * Mathf.PI * 2 / seconds);
                    buffer[x] = (white * .07f + filtered * .58f + .065f * Mathf.Sin(t * Mathf.PI * 2f * 53f)) * m;
                }
                else if (kind == 1)
                    buffer[x] = (.30f * Mathf.Sin(t * Mathf.PI * 2f * 44f) + filtered * .77f) *
                        (.74f + .26f * Mathf.Sin(t * Mathf.PI * 2f * 7f));
                else
                    buffer[x] = .35f * Mathf.Exp(-t * 6f) * Mathf.Clamp01(t * 100f) *
                        (Mathf.Sin(t * Mathf.PI * 2f * 622f) + .48f * Mathf.Sin(t * Mathf.PI * 2f * 944f));
            }
            var clip = AudioClip.Create(caption, buffer.Length, 1, sampleRate, false);
            clip.SetData(buffer, 0);
            return clip;
        }
        private void UpdateAudioMute()
        {
            ambience.mute = motor.mute = cues.mute = mute;
        }
        private void UpdateSound()
        {
            float separation = Mathf.Abs(hero.position.x - (autoMode ? auto.position.x : train.position.x));
            float proximity = 1f - Mathf.Clamp01(separation / 27f);
            bool moving = autoMode ? (runTime > 3 && runTime < RideSchedule.AutoArrival || runTime >= RideSchedule.AutoDeparture && runTime < RideSchedule.AutoDropoff) :
                (runTime < RideSchedule.Arrival || runTime >= RideSchedule.Departure);
            motor.volume = started ? (seated ? .18f : .27f * proximity) * (moving ? 1f : .36f) : 0f;
            motor.pitch = moving ? (autoMode ? 1.52f : .95f) : .69f;
        }
        private void Chime(float pitch)
        {
            if (cues == null || mute) return;
            cues.pitch = pitch;
            cues.Play();
        }
    }
}
