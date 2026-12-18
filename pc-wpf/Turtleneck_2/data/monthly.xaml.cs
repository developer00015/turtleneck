using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using LiveCharts;
using LiveCharts.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace Turtleneck_2.data
{
    /// <summary>
    /// monthly.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class monthly : Page
    {
        public SeriesCollection SeriesCollection { get; set; }
        public string[] XMarks { get; set; }
        public Func<double, string> Values { get; set; }

        public ObservableCollection<int> ChartValues { get; set; }

        IFirebaseClient client;

        public monthly()
        {
            InitializeComponent();

            IFirebaseConfig config = new FirebaseConfig
            {
                AuthSecret = "YOUR_FIREBASE_DATABASE_SECRET",
                BasePath = "https://YOUR-PROJECT-ID-default-rtdb.firebaseio.com/"
            };

            client = new FireSharp.FirebaseClient(config);

            ChartValues = new ObservableCollection<int>();
            SeriesCollection = new SeriesCollection();

            FetchDataAndUpdateChart();
        }
        private async void FetchDataAndUpdateChart()
        {
            FirebaseResponse[] daily = new FirebaseResponse[31];
            int[] num = new int[31];
            List<DailyData> dataList = new List<DailyData>();

            DateTime start = new DateTime(2024, 9, 1);
            DateTime end = new DateTime(2024, 9, 30);

            for (DateTime current = start; current <= end; current = current.AddDays(1))
            {
                string s = $"Count1/{current.Year}/{current.Month}/{current.Day}";
                try
                {
                    // Firebase로부터 데이터 가져오기
                    daily[current.Day - 1] = await client.GetAsync(s);

                    if (daily[current.Day - 1] != null && daily[current.Day - 1].Body != "null")
                    {
                        num[current.Day - 1] = daily[current.Day - 1].ResultAs<int>();
                        // 리스트에 추가 (정상 데이터)
                        dataList.Add(new DailyData
                        {
                            Date = current.ToShortDateString(),
                            Value = num[current.Day - 1]
                        });
                    }
                    else
                    {
                        num[current.Day - 1] = 0;

                        // 리스트에 추가 (데이터가 없는 경우 0으로 설정)
                        dataList.Add(new DailyData
                        {
                            Date = current.ToShortDateString(),
                            Value = 0
                        });
                    }
                }
                catch (Exception)
                {
                    // 조회에 실패한 날은 0으로 표시
                    num[current.Day - 1] = 0;
                }
            }

            ColumnSeries ls = new ColumnSeries();
            ls.Title = "daily Count";
            int[] day = UpdateChart(num);

            ls.Values = new ChartValues<int> { day[0], day[1], day[2], day[3], day[4], day[5], day[6],
                day[7], day[8], day[9], day[10], day[11], day[12], day[13], day[14], day[15], day[16],
                day[17], day[18], day[19], day[20], day[21], day[22], day[23], day[24], day[25],
                day[26], day[27], day[28], day[29], day[30] };

            SeriesCollection.Add(ls);

            XMarks = new string[31];
            for (int i = 1; i <= 31; i++)
            {
                XMarks[i - 1] = i + "일";
            }

            Values = ValueSource => ValueSource.ToString();

            DataContext = this;
            dataGrid.ItemsSource = dataList;
        }


        private int[] UpdateChart(int[] num)
        {
            ChartValues.Clear();
            int[] daily = new int[31];
            for (int i = 0; i < num.Length; i++)
                daily[i] += num[i];

            return daily;
        }
    }

    // 표에 표시할 날짜별 데이터
    public class DailyData
    {
        public string Date { get; set; }
        public int Value { get; set; }
    }
}
