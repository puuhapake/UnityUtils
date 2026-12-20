using System;
using System.Collections.Generic;

using UnityEngine;


public class InteractiveRadio : MonoBehaviour
{
    [Serializable]
    public class RadioChannel
    {
        public string Name;
        public float Frequency;
        public AudioClip[] Tracks;
        public AudioSource Source;
        public AudioSource CrossfadeSource;

        [NonSerialized] public List<int> TrackMix;
        [NonSerialized] public int PrevTrackIndex = -1;
        [NonSerialized] public AudioSource ActiveSource;
        [NonSerialized] public float SourceBaseVolume;
        [NonSerialized] public float CrossfadeSourceBaseVolume;
        [NonSerialized] public float ActiveWeight;
        [NonSerialized] public float IncomingWeight;
        [NonSerialized] public double TrackEndTime;
        [NonSerialized] public double IncomingTrackEndTime;
        [NonSerialized] public double CrossfadeStartTime;
        [NonSerialized] public double CrossfadeEndTime;
        [NonSerialized] public bool IsCrossfading;
        [NonSerialized] public bool IsPlayable;
    }

    private const double SCHEDULE_LEAD_SECONDS = 0.02;
    private const float MIN_TUNING_RANGE = 0.0001f;

    [SerializeField] private RadioChannel[] channels;
    [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
    [SerializeField] private bool isOn = true;
    [SerializeField, Min(0f)] private float crossfadeDuration = 0f;
    [SerializeField] private float frequency = 96.7f;
    [SerializeField] private float minFrequency = 87.5f;
    [SerializeField] private float maxFrequency = 108f;
    [SerializeField, Min(0f)] private float tuningRange = 0.5f;
    [SerializeField] private float tuningLockRange = 1f;
    [SerializeField] private AudioSource staticSource;

    private float staticSourceBaseVolume;

    public float Frequency => frequency;
    public float MinFrequency => minFrequency;
    public float MaxFrequency => maxFrequency;
    public float MasterVolume => masterVolume;

    private void Awake()
    {
        Initialize();
        InitializeStaticSource();
        ApplyVolumes();
    }

    private void Update()
    {
        double dspTime = AudioSettings.dspTime;

        if (channels != null)
        {
            for (int channelIndex = 0; channelIndex < channels.Length; channelIndex++)
            {
                RadioChannel channel = channels[channelIndex];
                if (channel == null || !channel.IsPlayable)
                {
                    continue;
                }

                if (channel.IsCrossfading)
                {
                    AdvanceCrossfade(channel, dspTime);
                    continue;
                }

                if (CanCrossfade(channel) && dspTime >= channel.TrackEndTime - crossfadeDuration)
                {
                    StartCrossfade(channel, dspTime);
                    continue;
                }
                
                if (dspTime >= channel.TrackEndTime)
                {
                    CueTrack(channel);
                }
            }
        }

        ApplyVolumes();
    }

    public void IsOn(bool isOn)
    {
        this.isOn = isOn;
    }

    public void Toggle()
    {
        IsOn(!isOn);
    }

    public void Volume(float volume)
    {
        this.masterVolume = Mathf.Clamp01(volume);
    }

    public void SetFrequency(float value)
    {
        frequency = Mathf.Clamp(value, minFrequency, maxFrequency);
    }

    public void NudgeFrequency(float delta)
    {
        SetFrequency(frequency + delta);
    }

    private void Initialize()
    {
        if (channels == null || channels.Length == 0)
        {
            return;
        }

        foreach (RadioChannel channel in channels)
        {
            InitializeChannel(channel);
        }
    }

    private void InitializeStaticSource()
    {
        if (staticSource == null)
        {
            staticSourceBaseVolume = 0f;
            return;
        }

        staticSource.playOnAwake = false;
        staticSource.loop = true;
        staticSourceBaseVolume = staticSource.volume;
        staticSource.Play();
    }

    private void InitializeChannel(RadioChannel channel)
    {
        if (channel == null)
        {
            return;
        }

        channel.TrackMix = new List<int>();
        channel.PrevTrackIndex = -1;
        channel.IsPlayable = false;
        channel.IsCrossfading = false;
        channel.ActiveWeight = 1f;
        channel.IncomingWeight = 0f;

        if (channel.Source == null)
        {
            return;
        }

        if (!HasValidClip(channel))
        {
            return;
        }

        channel.Source.playOnAwake = false;
        channel.Source.loop = false;
        channel.SourceBaseVolume = channel.Source.volume;

        if (channel.CrossfadeSource != null && channel.CrossfadeSource != channel.Source)
        {
            channel.CrossfadeSource.playOnAwake = false;
            channel.CrossfadeSource.loop = false;
            channel.CrossfadeSourceBaseVolume = channel.CrossfadeSource.volume;
        }
        else
        {
            channel.CrossfadeSourceBaseVolume = 0f;
        }

        channel.ActiveSource = channel.Source;
        channel.IsPlayable = true;

        CueTrack(channel);
    }

    private void CueTrack(RadioChannel channel)
    {
        if (!channel.IsPlayable)
        {
            return;
        }

        int clipIndex = TakeNextClipIndex(channel);
        if (clipIndex < 0)
        {
            channel.IsPlayable = false;
            return;
        }

        AudioClip clip = channel.Tracks[clipIndex];
        double startDspTime = AudioSettings.dspTime + SCHEDULE_LEAD_SECONDS;

        channel.ActiveSource.clip = clip;
        channel.ActiveSource.PlayScheduled(startDspTime);
        channel.TrackEndTime = startDspTime + clip.length;
    }

    private bool CanCrossfade(RadioChannel channel)
    {
        if (crossfadeDuration <= 0f)
        {
            return false;
        }

        if (channel.CrossfadeSource == null || channel.CrossfadeSource == channel.Source)
        {
            return false;
        }

        return true;
    }

    private void StartCrossfade(RadioChannel channel, double dspTime)
    {
        int clipIndex = TakeNextClipIndex(channel);
        if (clipIndex < 0)
        {
            channel.IsPlayable = false;
            return;
        }

        AudioClip incomingClip = channel.Tracks[clipIndex];
        AudioSource incomingSource = GetIncomingSource(channel);
        double effectiveDuration = Math.Min(crossfadeDuration, incomingClip.length);
        double crossfadeStart = Math.Max(channel.TrackEndTime - effectiveDuration, dspTime + SCHEDULE_LEAD_SECONDS);

        incomingSource.clip = incomingClip;
        incomingSource.PlayScheduled(crossfadeStart);

        channel.CrossfadeStartTime = crossfadeStart;
        channel.CrossfadeEndTime = crossfadeStart + effectiveDuration;
        channel.IncomingTrackEndTime = crossfadeStart + incomingClip.length;
        channel.IsCrossfading = true;
    }

    private void AdvanceCrossfade(RadioChannel channel, double dspTime)
    {
        if (dspTime >= channel.CrossfadeEndTime)
        {
            FinalizeCrossfade(channel);
            return;
        }

        double duration = channel.CrossfadeEndTime - channel.CrossfadeStartTime;
        double progress = duration > 0.0 ? (dspTime - channel.CrossfadeStartTime) / duration : 1.0;
        progress = Math.Max(0.0, Math.Min(1.0, progress));

        channel.ActiveWeight = 1f - (float)progress;
        channel.IncomingWeight = (float)progress;
    }

    private void FinalizeCrossfade(RadioChannel channel)
    {
        channel.ActiveSource = GetIncomingSource(channel);
        channel.TrackEndTime = channel.IncomingTrackEndTime;
        channel.ActiveWeight = 1f;
        channel.IncomingWeight = 0f;
        channel.IsCrossfading = false;
    }

    private AudioSource GetIncomingSource(RadioChannel channel)
    {
        return channel.ActiveSource == channel.Source
            ? channel.CrossfadeSource
            : channel.Source;
    }

    private int TakeNextClipIndex(RadioChannel channel)
    {
        for (int attempt = 0; attempt < channel.Tracks.Length; attempt++)
        {
            if (channel.TrackMix.Count == 0)
            {
                RefillMix(channel);
            }

            int last = channel.TrackMix.Count - 1;
            int clipIndex = channel.TrackMix[last];
            channel.TrackMix.RemoveAt(last);

            if (channel.Tracks[clipIndex] == null)
            {
                continue;
            }

            channel.PrevTrackIndex = clipIndex;
            return clipIndex;
        }

        return -1;
    }

    private void RefillMix(RadioChannel channel)
    {
        channel.TrackMix.Clear();

        for (int clipIndex = 0; clipIndex < channel.Tracks.Length; clipIndex++)
        {
            channel.TrackMix.Add(clipIndex);
        }

        for (int i = channel.TrackMix.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (channel.TrackMix[i], channel.TrackMix[j]) = (channel.TrackMix[j], channel.TrackMix[i]);
        }

        int a = channel.TrackMix.Count - 1;
        if (channel.TrackMix.Count > 1 && channel.TrackMix[a] == channel.PrevTrackIndex)
        {
            int b = UnityEngine.Random.Range(0, a);
            (channel.TrackMix[a], channel.TrackMix[b]) = (channel.TrackMix[b], channel.TrackMix[a]);
        }
    }

    private RadioChannel FindNearestChannel(out float nearestWeight)
    {
        RadioChannel nearestChannel = null;
        nearestWeight = 0f;
        float range = Mathf.Max(tuningRange, MIN_TUNING_RANGE);
        float lockRange = Mathf.Min(tuningLockRange, range);
        float fadeRange = Mathf.Max(range - lockRange, MIN_TUNING_RANGE);

        for (int channelIndex = 0; channelIndex < channels.Length; channelIndex++)
        {
            RadioChannel channel = channels[channelIndex];
            if (channel == null || !channel.IsPlayable)
            {
                continue;
            }

            float distance = Mathf.Abs(frequency - channel.Frequency);
            float channelWeight = distance <= lockRange
                ? 1f
                : Mathf.Clamp01(1f - (distance - lockRange) / fadeRange);

            if (channelWeight > nearestWeight)
            {
                nearestWeight = channelWeight;
                nearestChannel = channel;
            }
        }

        return nearestChannel;
    }

    private void ApplyVolumes()
    {
        float gate = isOn ? masterVolume : 0f;
        float nearestWeight = 0f;

        if (channels != null)
        {
            RadioChannel nearestChannel = FindNearestChannel(out nearestWeight);

            for (int channelIndex = 0; channelIndex < channels.Length; channelIndex++)
            {
                RadioChannel channel = channels[channelIndex];
                if (channel == null)
                {
                    continue;
                }

                float channelWeight = channel == nearestChannel ? nearestWeight : 0f;
                ApplyChannelVolume(channel, channelWeight * gate);
            }
        }

        ApplyStaticVolume((1f - nearestWeight) * gate);
    }

    private void ApplyStaticVolume(float volumeScale)
    {
        if (staticSource == null)
        {
            return;
        }

        staticSource.volume = staticSourceBaseVolume * volumeScale;
    }

    private void ApplyChannelVolume(RadioChannel channel, float gateVolume)
    {
        ApplySourceVolume(channel, channel.ActiveSource, channel.ActiveWeight, gateVolume);
        ApplySourceVolume(channel, GetIncomingSource(channel), channel.IncomingWeight, gateVolume);
    }

    private void ApplySourceVolume(RadioChannel channel, AudioSource source, float weight, float gateVolume)
    {
        if (source == null)
        {
            return;
        }

        float baseVolume = source == channel.Source
            ? channel.SourceBaseVolume
            : channel.CrossfadeSourceBaseVolume;

        source.volume = baseVolume * weight * gateVolume;
    }

    private bool HasValidClip(RadioChannel channel)
    {
        if (channel.Tracks == null)
        {
            return false;
        }

        foreach (AudioClip clip in channel.Tracks)
        {
            if (clip != null)
            {
                return true;
            }
        }

        return false;
    }

    private void OnValidate()
    {
        if (maxFrequency < minFrequency)
        {
            maxFrequency = minFrequency;
        }

        frequency = Mathf.Clamp(frequency, minFrequency, maxFrequency);
        tuningLockRange = Mathf.Clamp(tuningLockRange, 0f, tuningRange);

        if (channels == null)
        {
            return;
        }

        for (int channelIndex = 0; channelIndex < channels.Length; channelIndex++)
        {
            RadioChannel channel = channels[channelIndex];
            if (channel == null)
            {
                continue;
            }

            for (int otherIndex = channelIndex + 1; otherIndex < channels.Length; otherIndex++)
            {
                RadioChannel other = channels[otherIndex];
                if (other == null)
                {
                    continue;
                }

                if (Mathf.Abs(channel.Frequency - other.Frequency) < tuningRange * 2f)
                {
                    Debug.LogWarning($"Radio channels '{channel.Name}' and '{other.Name}' have overlapping tuning ranges.", this);
                }
            }
        }
    }
}
