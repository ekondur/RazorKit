using System.Linq;

namespace RazorKit.ChartJs.Models
{
    class Chart
    {
        public ChartType? Type { get; set; }
        public Data Data { get; set; }
        public Options Options { get; set; }

        internal Chart ForRender()
        {
            var datasets = Data?.Datasets;
            if (datasets == null || datasets.Count == 0) return this;

            var chart = (Chart)MemberwiseClone();
            var first = datasets[0];
            if (!Type.HasValue && datasets.All(d => d.Type == first.Type))
                chart.Type = first.Type;

            // Chart.js resolves named scales using options.indexAxis before applying dataset defaults.
            if (Options?.IndexAxis == null && first.IndexAxis.HasValue &&
                datasets.All(d => d.IndexAxis == first.IndexAxis))
            {
                chart.Options = Options?.Copy() ?? new Options();
                chart.Options.IndexAxis = first.IndexAxis;
            }
            return chart;
        }
    }
}
