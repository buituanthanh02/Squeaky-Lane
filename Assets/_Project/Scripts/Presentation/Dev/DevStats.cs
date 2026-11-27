using System;
using System.Diagnostics;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;

namespace SqueakyLane.Presentation
{
    // 028: số đo cho bảng dev. Chỉ chạy khi bảng đang mở hoặc đang ghim dòng FPS.
    // Số nào máy hoặc bản build không cho đọc thì trả -1 để giao diện ghi "không đọc được" thay vì số bịa.
    public sealed class DevStats : IDisposable
    {
        private const int Samples = 240;
        private const double Megabyte = 1024 * 1024;
        private readonly float[] frames = new float[Samples];
        private readonly float[] sorted = new float[Samples];
        private readonly FrameTiming[] timings = new FrameTiming[1];
        private ProfilerRecorder mainThread, systemMemory, drawCalls, batches, triangles;
        private int count, next;
        private float refresh;
        private double lastCpu = -1, lastWall;

        public float Fps { get; private set; }
        public float AverageFps { get; private set; }
        public float LowFps { get; private set; }
        public float FrameMs { get; private set; }
        public float CpuFrameMs { get; private set; } = -1;
        public float GpuFrameMs { get; private set; } = -1;
        public float CpuPercent { get; private set; } = -1;
        public float GameMemoryMb { get; private set; } = -1;
        public float UnityUsedMb { get; private set; }
        public float UnityReservedMb { get; private set; }
        public float ScriptMemoryMb { get; private set; }
        public float GraphicsMemoryMb { get; private set; } = -1;
        public long DrawCalls { get; private set; } = -1;
        public long Batches { get; private set; } = -1;
        public long Triangles { get; private set; } = -1;

        public DevStats()
        {
            mainThread = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15);
            systemMemory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
            drawCalls = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
            triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        }

        public void Dispose()
        {
            mainThread.Dispose();
            systemMemory.Dispose();
            drawCalls.Dispose();
            batches.Dispose();
            triangles.Dispose();
        }

        // Gọi mỗi frame; số chữ chỉ làm mới 4 lần mỗi giây để đọc được và không tốn.
        public void Sample(float seconds)
        {
            if (seconds <= 0) { return; }
            frames[next] = seconds;
            next = (next + 1) % Samples;
            count = Mathf.Min(count + 1, Samples);
            FrameTimingManager.CaptureFrameTimings();
            refresh -= seconds;
            if (refresh > 0) { return; }
            refresh = .25f;

            Array.Copy(frames, sorted, count);
            Summarize(sorted, count, out float average, out float low);
            Fps = 1 / seconds;
            AverageFps = average;
            LowFps = low;
            FrameMs = average > 0 ? 1000 / average : 0;

            if (FrameTimingManager.GetLatestTimings(1, timings) > 0)
            {
                CpuFrameMs = timings[0].cpuFrameTime > 0 ? (float)timings[0].cpuFrameTime : -1;
                GpuFrameMs = timings[0].gpuFrameTime > 0 ? (float)timings[0].gpuFrameTime : -1;
            }

            if (CpuFrameMs < 0 && mainThread.Valid && mainThread.LastValue > 0) { CpuFrameMs = mainThread.LastValue * 1e-6f; }
            GameMemoryMb = Value(systemMemory) > 0 ? (float)(Value(systemMemory) / Megabyte) : -1;
            UnityUsedMb = (float)(Profiler.GetTotalAllocatedMemoryLong() / Megabyte);
            UnityReservedMb = (float)(Profiler.GetTotalReservedMemoryLong() / Megabyte);
            ScriptMemoryMb = (float)(Profiler.GetMonoUsedSizeLong() / Megabyte);
            long graphics = Profiler.GetAllocatedMemoryForGraphicsDriver();
            GraphicsMemoryMb = graphics > 0 ? (float)(graphics / Megabyte) : -1;
            DrawCalls = Value(drawCalls);
            Batches = Value(batches);
            Triangles = Value(triangles);
            MeasureCpu();
        }

        private static long Value(ProfilerRecorder recorder) => recorder.Valid && recorder.LastValue > 0 ? recorder.LastValue : -1;

        // Phần trăm CPU của riêng tiến trình game, chia cho số nhân.
        private void MeasureCpu()
        {
            double now = Time.realtimeSinceStartupAsDouble;
            if (lastCpu >= 0 && now - lastWall < .5) { return; }
            try
            {
                using (var process = Process.GetCurrentProcess())
                {
                    double used = process.TotalProcessorTime.TotalSeconds;
                    if (lastCpu >= 0 && used >= lastCpu)
                    {
                        CpuPercent = (float)((used - lastCpu) / (now - lastWall) / Mathf.Max(1, SystemInfo.processorCount) * 100);
                    }

                    lastCpu = used;
                    lastWall = now;
                }
            }
            catch (Exception)
            {
                CpuPercent = -1;
                lastWall = now;
            }
        }

        // FPS trung bình và FPS của 1% khung chậm nhất. `values` bị sắp xếp lại.
        public static void Summarize(float[] values, int length, out float average, out float low)
        {
            average = low = 0;
            if (values == null || length <= 0) { return; }
            Array.Sort(values, 0, length);
            double sum = 0;
            for (int i = 0; i < length; i++) { sum += values[i]; }
            int worst = Mathf.Max(1, Mathf.CeilToInt(length * .01f));
            double slow = 0;
            for (int i = length - worst; i < length; i++) { slow += values[i]; }
            average = sum > 0 ? (float)(length / sum) : 0;
            low = slow > 0 ? (float)(worst / slow) : 0;
        }
    }
}
