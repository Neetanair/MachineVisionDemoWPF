using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MachineVision.Model
{
    public class InspectionResult
    {
        public int Id { get; set; }

        public string ImageName { get; set; }

        public string Result { get; set; }

        public int BrightnessScore { get; set; }

        public DateTime Timestamp { get; set; }
    }
}
