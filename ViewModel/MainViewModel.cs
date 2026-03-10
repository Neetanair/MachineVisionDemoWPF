using MachineVision.Command;
using MachineVision.Model;
using MachineVision.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Media.Imaging;
using System.Drawing;
using System.IO;

namespace MachineVision.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        ImageProcessingService imageService = new ImageProcessingService();
        DatabaseService databaseService = new DatabaseService();

        Bitmap loadedBitmap;

        public RelayCommand LoadImageCommand { get; }
        public RelayCommand RunInspectionCommand { get; }

        public MainViewModel()
        {
            LoadImageCommand = new RelayCommand(LoadImage);
            RunInspectionCommand = new RelayCommand(RunInspection);

            InspectionHistory = new ObservableCollection<InspectionResult>();


            LoadInspectionHistory();
        }

        private BitmapImage loadedImage;

        public BitmapImage LoadedImage
        {
            get => loadedImage;
            set
            {
                loadedImage = value;
                PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(LoadedImage)));
            }
        }

        private string inspectionResult;

        public string InspectionResult
        {
            get => inspectionResult;
            set
            {
                inspectionResult = value;
                PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(InspectionResult)));
            }
        }

        private int brightnessScore;

        public int BrightnessScore
        {
            get => brightnessScore;
            set
            {
                brightnessScore = value;
                PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(BrightnessScore)));
            }
        }

        public ObservableCollection<InspectionResult> InspectionHistory
            = new ObservableCollection<InspectionResult>();

        void LoadImage()
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "Images|*.png;*.jpg;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                LoadedImage = new BitmapImage(new System.Uri(dialog.FileName));

                loadedBitmap = new Bitmap(dialog.FileName);
            }
        }

        void RunInspection()
        {
            if (loadedBitmap == null)
                return;

            BrightnessScore = imageService.CalculateBrightness(loadedBitmap);

            InspectionResult = BrightnessScore > 100 ? "PASS" : "FAIL";

            var result = new InspectionResult
            {
                ImageName = "Image",
                Result = InspectionResult,
                BrightnessScore = BrightnessScore,
                Timestamp = System.DateTime.Now
            };

            databaseService.SaveResult(result);

            LoadInspectionHistory();
        }

       

        private void LoadInspectionHistory()
        {
            var results = databaseService.GetHistory();

            foreach (var r in results)
            {
                InspectionHistory.Add(r);
            }
        }
    }
}
