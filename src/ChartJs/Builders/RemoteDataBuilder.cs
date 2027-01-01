using System;
using Newtonsoft.Json;

namespace RazorKit.ChartJs.Builders
{
    /// <summary>Maps JSON arrays to Chart.js labels and datasets.</summary>
    public sealed class RemoteDataBuilder
    {
        internal string Endpoint;
        private string _labels = "labels";
        private string _datasets = "datasets";
        private string _error;

        /// <summary>Set the JSON GET endpoint.</summary>
        public RemoteDataBuilder Url(string url) { Endpoint = url; return this; }
        /// <summary>Set a dot-separated path to the labels array.</summary>
        public RemoteDataBuilder LabelsField(string path) { _labels = Path(path); return this; }
        /// <summary>Set a dot-separated path to the array of dataset objects.</summary>
        public RemoteDataBuilder DatasetsField(string path) { _datasets = Path(path); return this; }
        /// <summary>Call a named JavaScript function with the error and chart.</summary>
        public RemoteDataBuilder OnError(string name)
        {
            if (name == null || !System.Text.RegularExpressions.Regex.IsMatch(name,
                @"^[a-zA-Z_$][a-zA-Z0-9_$]*(\.[a-zA-Z_$][a-zA-Z0-9_$]*)*\z"))
                throw new ArgumentException("Expected a JavaScript function name.", nameof(name));
            _error = name;
            return this;
        }

        private static string Path(string path) => string.IsNullOrWhiteSpace(path)
            ? throw new ArgumentException("Missing field path.", nameof(path)) : path;

        internal string Render(string id, string config, JsonSerializerSettings settings)
        {
            var source = JsonConvert.SerializeObject(new { url = Endpoint, labels = _labels, datasets = _datasets }, settings);
            return @"<script>
(function(chart, source, onError) {
    let active;
    chart.reloadData = async function() {
        if (active) active.abort();
        const request = active = new AbortController();
        try {
            const response = await fetch(source.url, {signal: request.signal});
            if (!response.ok) throw new Error('Chart request failed: ' + response.status);
            const json = await response.json();
            if (active !== request || !chart.canvas) return false;
            const read = path => path.split('.').reduce((value, key) => value == null ? undefined : value[key], json);
            const labels = read(source.labels), datasets = read(source.datasets);
            if (!Array.isArray(labels) || !Array.isArray(datasets) ||
                datasets.some(item => !item || !Array.isArray(item.data)))
                throw new Error('Expected labels and datasets with data arrays.');
            chart.data.labels = labels;
            chart.data.datasets = datasets;
            chart.update();
            return true;
        } catch (error) {
            if (!request.signal.aborted && chart.canvas) onError(error, chart);
            return false;
        } finally {
            if (active === request) active = null;
        }
    };
    chart.reloadData();
})(new Chart(document.getElementById(" + id + "), " + config + "), " + source + ", " + (_error ?? "console.error") + @");
</script>";
        }
    }
}
