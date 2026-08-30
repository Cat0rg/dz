using Microsoft.ML.Data;

namespace HomeworkWeb.Models
{
    public class ImageModelInput
    {
        [LoadColumn(0)]
        public string ImagePath;

        [LoadColumn(1)]
        public string Label;
    }

    public class ImageModelOutput
    {
        public string ImagePath;
        public string Label;
        public string PredictedLabel;
        public float[] Score;
    }
}
