using BepInEx.Logging;
using Diz.Utils;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace TFOP.Client.MainMenu.Background
{
    public class VideoFrameDecoder
    {

        private Process? FFmpegProcess;
        public const int FrameWidth = 1024;
        public const int FrameHeight = 1024;
        public const int FrameRate = 30;
        const int BytesPerPixel = 3;
        public const int FrameSize = FrameWidth * FrameHeight * BytesPerPixel;
        private Thread? DecoderThread;
        private readonly object FrameLock = new object();
        const int BufferCapacity = 16;
        readonly byte[][] BufferedFrames = new byte[BufferCapacity][];
        private int ReadIndex = 0;
        private int WriteIndex = 0;
        int BufferedFrameCount = 0;
        private volatile bool StopRequest;
        public int AvailableFrames
        {
            get
            {
                lock (FrameLock)
                {
                    return BufferedFrameCount;
                }
            }
        }

        public VideoFrameDecoder()
        {
            for (int i = 0; i < BufferCapacity;)
            {
                BufferedFrames[i] = new byte[FrameSize];
                i++;
            }
        }

        private static readonly ManualLogSource Log = Logger.CreateLogSource("TFOP.Video");

        private ProcessStartInfo CreateStartInfo(string ffmpegPath, string videoPath)
        {
            var processStartInfo = new ProcessStartInfo()
            {
                FileName = ffmpegPath,
                Arguments = $"-hide_banner -loglevel error -nostdin -stream_loop -1 -i \"{videoPath}\" -map 0:v:0 -an -vf scale={FrameWidth}:{FrameHeight},fps={FrameRate},vflip -pix_fmt rgb24 -f rawvideo pipe:1",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
            };

            return processStartInfo;
        }

        public bool StartDecoder(string ffmpegPath, string videoPath)
        {
            if (!File.Exists(ffmpegPath) || !File.Exists(videoPath))
            {
                return false;
            }

            if (FFmpegProcess != null && !FFmpegProcess.HasExited && DecoderThread != null && DecoderThread.IsAlive && !StopRequest)
            {
                return true;
            }

            if (FFmpegProcess != null || DecoderThread != null)
            {
                StopDecoder();

                if (FFmpegProcess != null || DecoderThread != null)
                {
                    return false;
                }
            }

            FFmpegProcess = null;

            try
            {
                var processStartInfo = CreateStartInfo(ffmpegPath, videoPath);

                FFmpegProcess = Process.Start(processStartInfo);

                if (FFmpegProcess == null)
                {
                    return false;
                }

                FFmpegProcess.ErrorDataReceived += OnDecoderError;
                FFmpegProcess.BeginErrorReadLine();

                var stream = FFmpegProcess.StandardOutput.BaseStream;

                StopRequest = false;

                lock (FrameLock)
                {
                    ReadIndex = 0;
                    WriteIndex = 0;
                    BufferedFrameCount = 0;
                }

                var decodeThread = new Thread(() => DecodeFrames(stream));
                DecoderThread = decodeThread;
                DecoderThread.IsBackground = true;

                DecoderThread.Start();
            }
            catch (Exception ex)
            {
                Log.LogError(ex);
                StopDecoder();
                return false;
            }

            return FFmpegProcess != null;
        }

        public void StopDecoder()
        {
            StopRequest = true;

            lock (FrameLock)
            {
                Monitor.PulseAll(FrameLock);
            }

            if (FFmpegProcess == null)
            {
                return;
            }

            if (!FFmpegProcess.HasExited)
            {
                try
                {
                    FFmpegProcess.Kill();
                }
                catch (Exception ex)
                {
                    Log.LogError(ex);
                    return;
                }
            }

            if (DecoderThread != null && DecoderThread.IsAlive)
            {
                if (!DecoderThread.Join(250))
                {
                    Log.LogWarning("Thread is still running after 250 milliseconds!");
                    return;
                }
            }

            FFmpegProcess.Dispose();
            FFmpegProcess = null;
            DecoderThread = null;

            lock (FrameLock)
            {
                ReadIndex = 0;
                WriteIndex = 0;
                BufferedFrameCount = 0;
            }
        }

        private void OnDecoderError(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                Log.LogError(e.Data);
            }
        }

        private bool ReadFrame(Stream stream, byte[] frameBuffer)
        {
            int totalBytesCount = 0;

            if (frameBuffer.Length != FrameSize)
            {
                return false;
            }

            while (totalBytesCount < FrameSize)
            {
                var bytesRead = stream.Read(frameBuffer, totalBytesCount, FrameSize - totalBytesCount);

                if (bytesRead == 0)
                {
                    return false;
                }

                totalBytesCount += bytesRead;
            }

            return true;
        }

        private void DecodeFrames(Stream stream)
        {
            byte[] frameBuffer = new byte[FrameSize];

            try
            {
                var stopwatch = Stopwatch.StartNew();

                while (!StopRequest)
                {
                    var startTime = stopwatch.ElapsedMilliseconds;

                    if (!ReadFrame(stream, frameBuffer))
                    {
                        break;
                    }

                    var readDuration = stopwatch.ElapsedMilliseconds - startTime;

                    if (readDuration > 80)
                    {
                        Log.LogWarning($"Read Durtion is greater than 80 milliseconds, Read duration: {readDuration}, Delay occurred {stopwatch.ElapsedMilliseconds}");
                    }

                    lock (FrameLock)
                    {
                        while (BufferedFrameCount == BufferCapacity && !StopRequest)
                        {
                            Monitor.Wait(FrameLock);
                        }

                        if (StopRequest)
                        {
                            break;
                        }

                        Buffer.BlockCopy(frameBuffer, 0, BufferedFrames[WriteIndex], 0, FrameSize);

                        WriteIndex = (WriteIndex + 1) % BufferCapacity;

                        BufferedFrameCount++;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!StopRequest)
                {
                    Log.LogError(ex);
                }
            }
        }

        public bool TryCopyFrame(byte[] destination)
        {
            if (destination.Length != FrameSize)
            {
                return false;
            }

            lock (FrameLock)
            {
                if (BufferedFrameCount == 0 || StopRequest)
                {
                    return false;
                }

                Buffer.BlockCopy(BufferedFrames[ReadIndex], 0, destination, 0, FrameSize);

                ReadIndex = (ReadIndex + 1) % BufferCapacity;

                BufferedFrameCount--;

                Monitor.PulseAll(FrameLock);
            }

            return true;
        }
    }
}
