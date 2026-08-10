using System.Diagnostics;
using System.IO;

namespace WindowsFoulPlayer.Services
{
    public class ScreenRecordingService
    {
        private Process? ffmpegProcess;
        private string currentVideoFilePath = "";

        public bool IsRecording { get; private set; }

        public string CurrentVideoFilePath
        {
            get
            {
                return currentVideoFilePath;
            }
        }

        public void StopRecording()
        {
            if (!IsRecording)
            {
                return;
            }

            try
            {
                if (ffmpegProcess != null && !ffmpegProcess.HasExited)
                {
                    try
                    {
                        ffmpegProcess.StandardInput.WriteLine("q");
                        ffmpegProcess.StandardInput.Flush();
                    }
                    catch
                    {
                    }

                    if (!ffmpegProcess.WaitForExit(5000))
                    {
                        ffmpegProcess.Kill();
                        ffmpegProcess.WaitForExit(3000);
                    }
                }
            }
            catch
            {
            }

            IsRecording = false;
        }


        private string GetFfmpegPath()
        {
            string applicationFolder = AppContext.BaseDirectory;

            string ffmpegPath = Path.Combine(
                applicationFolder,
                "tools",
                "ffmpeg",
                "ffmpeg.exe"
            );

            return ffmpegPath;
        }

        public bool IsFfmpegAvailable()
        {
            string ffmpegPath = GetFfmpegPath();

            return File.Exists(ffmpegPath);
        }

        public bool StartRecording(string screenRecordingFolderPath)
        {
            if (IsRecording)
            {
                return false;
            }

            if (!IsFfmpegAvailable())
            {
                return false;
            }

            try
            {
                Directory.CreateDirectory(screenRecordingFolderPath);

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

                currentVideoFilePath = Path.Combine(
                    screenRecordingFolderPath,
                    "screen_recording_" + timestamp + ".mp4"
                );

                string ffmpegPath = GetFfmpegPath();

                string arguments =
                     "-y " +
                     "-f gdigrab " +
                     "-framerate 15 " +
                     "-i desktop " +
                     "-vcodec libx264 " +
                     "-preset veryfast " +
                     "-crf 23 " +
                     "-pix_fmt yuv420p " +
                     "\"" + currentVideoFilePath + "\"";

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = ffmpegPath,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = false,
                    RedirectStandardError = false
                };

                ffmpegProcess = new Process();
                ffmpegProcess.StartInfo = startInfo;
                ffmpegProcess.EnableRaisingEvents = true;

                ffmpegProcess.Start();

                IsRecording = true;

                return true;
            }
            catch
            {
                IsRecording = false;
                currentVideoFilePath = "";
                return false;
            }
        }

        public long GetCurrentVideoFileSizeBytes()
        {
            if (string.IsNullOrWhiteSpace(currentVideoFilePath))
            {
                return 0;
            }

            if (!File.Exists(currentVideoFilePath))
            {
                return 0;
            }

            FileInfo fileInfo = new FileInfo(currentVideoFilePath);

            return fileInfo.Length;
        }

        public bool HasReachedFileSizeLimit(int maxFileSizeMB)
        {
            if (maxFileSizeMB <= 0)
            {
                return false;
            }

            long maxFileSizeBytes = maxFileSizeMB * 1024L * 1024L;

            return GetCurrentVideoFileSizeBytes() >= maxFileSizeBytes;
        }
    }



}