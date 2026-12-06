using System;
using UnityEngine;

[Serializable]
public class GamePerformanceTracker
{
    private const int FrameTimeBufferSize = 60;

    private readonly IGameServiceManageable iGSM;
    private readonly float[] recentFrameTimes = new float[FrameTimeBufferSize];

    [SerializeField] float rawFrameTime;
    [SerializeField] int rawFrameRate;
    [SerializeField] float averageFrameTime;
    [SerializeField] int averageFrameRate;

    private float recentFrameTimeTotal;
    private int nextFrameTimeIndex;
    private int frameTimeSampleCount;

    public float RawFrameTime => rawFrameTime;
    public int RawFrameRate => rawFrameRate;
    public float AverageFrameTime => averageFrameTime;
    public int AverageFrameRate => averageFrameRate;

    public GamePerformanceTracker(IGameServiceManageable iGSM)
    {
        this.iGSM = iGSM;
    }

    public void Update(float deltaTime)
    {
        if (deltaTime <= 0f)
            return;

        UpdateFrameTime(deltaTime);
        UpdateFrameRate(deltaTime);
    }

    /// <summary>
    /// Updates the raw and moving-average frame times in milliseconds.
    /// <para>
    /// Unity's unscaled delta time is first stored as the raw frame time after converting
    /// seconds to milliseconds. The same delta time is also inserted into a 60-sample
    /// circular buffer in seconds, allowing the tracker to retain the most recent
    /// one-second set of samples at a typical 60 frames per second.
    /// </para>
    /// <para>
    /// When the buffer is still filling, its sample count is increased. Once all 60 slots
    /// contain data, the next sample replaces the oldest slot at the current ring index,
    /// and the removed value is subtracted from the running total before the new value is
    /// added. This keeps the buffer sum constant in size and avoids recalculating totals
    /// across the entire buffer for every frame.
    /// </para>
    /// <para>
    /// The average frame time is calculated as the running total divided by the number of
    /// valid samples, then converted from seconds to milliseconds. It remains based on only
    /// collected samples during startup and automatically transitions to a 60-sample rolling
    /// average after the buffer fills.
    /// </para>
    /// </summary>
    /// <param name="deltaTime">
    /// Positive elapsed time in seconds for the current frame.
    /// </param>
    private void UpdateFrameTime(float deltaTime)
    {
        rawFrameTime = deltaTime * 1000f;

        if (frameTimeSampleCount == recentFrameTimes.Length)
        {
            recentFrameTimeTotal -= recentFrameTimes[nextFrameTimeIndex];
        }
        else
        {
            frameTimeSampleCount++;
        }

        recentFrameTimes[nextFrameTimeIndex] = deltaTime;
        recentFrameTimeTotal += deltaTime;
        nextFrameTimeIndex = (nextFrameTimeIndex + 1) % recentFrameTimes.Length;

        averageFrameTime = recentFrameTimeTotal / frameTimeSampleCount * 1000f;
    }

    /// <summary>
    /// Updates the raw and moving-average frame rates in frames per second.
    /// <para>
    /// The raw frame rate represents the estimated rate for only the current frame. It is
    /// calculated by taking the reciprocal of the frame's positive delta time, then rounding
    /// the result to the nearest integer.
    /// </para>
    /// <para>
    /// The average frame rate is derived from the frame-time samples already accumulated by
    /// <see cref="UpdateFrameTime(float)"/>. During startup, the sample count is the number
    /// of valid samples collected so far. Dividing that count by the sum of their elapsed
    /// seconds produces the average number of frames represented by the accumulated time.
    /// Once the 60-sample buffer is full, this becomes a 60-sample rolling frame-rate
    /// average because <see cref="UpdateFrameTime(float)"/> replaces its oldest sample while
    /// maintaining the running frame-time total.
    /// </para>
    /// <para>
    /// The result is rounded to an integer before being stored. This method relies on
    /// <see cref="Update(float)"/> to reject non-positive delta times, ensuring frame-rate
    /// division does not receive a zero or negative value.
    /// </para>
    /// </summary>
    /// <param name="deltaTime">
    /// Positive elapsed time in seconds for the current frame.
    /// </param>
    private void UpdateFrameRate(float deltaTime)
    {
        rawFrameRate = Mathf.RoundToInt(1f / deltaTime);
        averageFrameRate = Mathf.RoundToInt(frameTimeSampleCount / recentFrameTimeTotal);
    }
}