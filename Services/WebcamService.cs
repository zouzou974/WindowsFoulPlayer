using DirectShowLib;
using OpenCvSharp;
using WindowsFoulPlayer.Models;

namespace WindowsFoulPlayer.Services
{
    public class WebcamService
    {
        public List<WebcamDevice> GetAvailableWebcams()
        {
            List<WebcamDevice> webcams = new List<WebcamDevice>();

            DsDevice[] devices = DsDevice.GetDevicesOfCat(FilterCategory.VideoInputDevice);

            for (int i = 0; i < devices.Length; i++)
            {
                webcams.Add(new WebcamDevice
                {
                    Index = i,
                    Name = devices[i].Name
                });
            }

            return webcams;
        }

        public string CaptureWebcamPhoto(string sessionFolderPath, int webcamDeviceIndex)
        {
            string webcamFolderPath = Path.Combine(sessionFolderPath, "webcam");
            Directory.CreateDirectory(webcamFolderPath);

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string photoPath = Path.Combine(webcamFolderPath, "webcam_" + timestamp + ".png");

            using VideoCapture capture = new VideoCapture(webcamDeviceIndex);

            if (!capture.IsOpened())
            {
                return "failed - webcam not available";
            }

            using Mat frame = new Mat();

            capture.Read(frame);

            if (frame.Empty())
            {
                return "failed - empty webcam frame";
            }

            Cv2.ImWrite(photoPath, frame);

            return photoPath;
        }
    }
}