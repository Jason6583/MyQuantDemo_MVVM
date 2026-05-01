namespace MyQuantDemo.Models
{
    public class FrequencyModel
    {
        public string DisplayName { get; set; }
        public string Value { get; set; }
        public static List<FrequencyModel> GetFrequencies()
        {
            return new List<FrequencyModel>
            {
                new FrequencyModel { DisplayName = "1分钟", Value = "60s" },
                new FrequencyModel { DisplayName = "3分钟", Value = "180s" },
                new FrequencyModel { DisplayName = "5分钟", Value = "300s" },
                new FrequencyModel { DisplayName = "15分钟", Value = "900s" },
                new FrequencyModel { DisplayName = "30分钟", Value = "1800s" },
                new FrequencyModel { DisplayName = "1小时", Value = "3600s" },
                new FrequencyModel { DisplayName = "2小时", Value = "7200s" },
                new FrequencyModel { DisplayName = "4小时", Value = "14400s" },
                new FrequencyModel { DisplayName = "日线", Value = "1d" },
                new FrequencyModel { DisplayName = "周线", Value = "1w" },
                new FrequencyModel { DisplayName = "月线", Value = "1mon" }
            };
        }
    }
}