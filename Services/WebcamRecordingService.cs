using System.Diagnostics;

namespace WindowsFoulPlayer.Services
{
    public class WebcamRecordingService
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


        public bool StartRecording(string webcamRecordingFolderPath, string webcamDeviceName)
        {
            if (IsRecording)
            {
                return false;
            }

            if (!IsFfmpegAvailable())
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(webcamDeviceName))
            {
                return false;
            }

            try
            {
                Directory.CreateDirectory(webcamRecordingFolderPath);

                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

                currentVideoFilePath = Path.Combine(
                    webcamRecordingFolderPath,
                    "webcam_recording_" + timestamp + ".mp4"
                );

                string ffmpegPath = GetFfmpegPath();

                string safeWebcamDeviceName = webcamDeviceName.Replace("\"", "\\\"");

                string arguments =
    "-y " +
    "-f dshow " +
    "-rtbufsize 100M " +
    "-i video=\"" + safeWebcamDeviceName + "\" " +
    "-r 15 " +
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

                Thread.Sleep(1500);

                if (ffmpegProcess.HasExited)
                {
                    IsRecording = false;
                    currentVideoFilePath = "";
                    return false;
                }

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
    }
}