using RazorKit.ChartJs.Models;

namespace RazorKit.ChartJs.Builders
{
    /// <summary>
    /// Datasets Configuration.
    /// </summary>
    public class DatasetsBuilder
    {
        private readonly Data _data;

        internal DatasetsBuilder(Data data)
        {
            _data = data;
        }

        /// <summary>
        /// Add a Line Chart.
        /// </summary>
        /// <returns></returns>
        public LineDatasetBuilder Line()
        {
            var dataset = new LineDataset { Type = ChartType.Line };
            _data.Datasets.Add(dataset);
            var builder = new LineDatasetBuilder(dataset);
            return builder;
        }

        /// <summary>
        /// Add a Radar Chart.
        /// </summary>
        /// <returns></returns>
        public RadarDatasetBuilder Radar()
        {
            var dataset = new RadarDataset { Type = ChartType.Radar };
            _data.Datasets.Add(dataset);
            var builder = new RadarDatasetBuilder(dataset);
            return builder;
        }

        /// <summary>
        /// Add a Bar Chart.
        /// </summary>
        /// <returns></returns>
        public BarDatasetBuilder Bar()
        {
            var dataset = new BarDataset { Type = ChartType.Bar };
            _data.Datasets.Add(dataset);
            var builder = new BarDatasetBuilder(dataset);
            return builder;
        }

        /// <summary>
        /// Add a Bubble Chart.
        /// </summary>
        /// <returns></returns>
        public BubbleDatasetBuilder Bubble()
        {
            var dataset = new BubbleDataset { Type = ChartType.Bubble };
            _data.Datasets.Add(dataset);
            var builder = new BubbleDatasetBuilder(dataset);
            return builder;
        }

        /// <summary>
        /// Add a Doughnut Chart.
        /// </summary>
        /// <returns></returns>
        public DoughnutPieDatasetBuilder Doughnut()
        {
            var dataset = new DoughnutPieDataset { Type = ChartType.Doughnut };
            _data.Datasets.Add(dataset);
            var builder = new DoughnutPieDatasetBuilder(dataset);
            return builder;
        }

        /// <summary>
        /// Add a Pie Chart.
        /// </summary>
        /// <returns></returns>
        public DoughnutPieDatasetBuilder Pie()
        {
            var dataset = new DoughnutPieDataset { Type = ChartType.Pie };
            _data.Datasets.Add(dataset);
            var builder = new DoughnutPieDatasetBuilder(dataset);
            return builder;
        }

        /// <summary>
        /// Add a Polar Area Chart.
        /// </summary>
        /// <returns></returns>
        public PolarAreaDatasetBuilder PolarArea()
        {
            var dataset = new PolarAreaDataset { Type = ChartType.PolarArea };
            _data.Datasets.Add(dataset);
            var builder = new PolarAreaDatasetBuilder(dataset);
            return builder;
        }

        /// <summary>
        /// Add a Scatter Chart.
        /// </summary>
        /// <returns></returns>
        public LineDatasetBuilder Scatter()
        {
            var dataset = new LineDataset { Type = ChartType.Scatter };
            _data.Datasets.Add(dataset);
            var builder = new LineDatasetBuilder(dataset);
            return builder;
        }
    }
}
