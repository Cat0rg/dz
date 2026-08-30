using Microsoft.ML.Data;

namespace HomeworkWeb.Models
{
    public class TitanicData
    {
        public float Pclass { get; set; }
        public float Age { get; set; }
        public float Sibsp { get; set; }
        public float Parch { get; set; }
        public float Fare { get; set; }
        public float Sex { get; set; }
        public float Embarked { get; set; }
    }

    public class TitanicPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool Survived { get; set; }
        public float Probability { get; set; }
        public float Score { get; set; }
    }
}
