using RazorKit.DataTables.Models;
using System;

namespace RazorKit.DataTables.Builders
{
    /// <summary>
    /// Data Configuration.
    /// </summary>
    public class DataSourceBuilder
    {
        /// <summary>Reload the table when the specified element changes. Reset paging by default.</summary>
        public DataSourceBuilder ReloadOnChange(string elementId, bool resetPaging = true)
        {
            if (string.IsNullOrWhiteSpace(elementId)) throw new ArgumentException("Expected an element ID.", nameof(elementId));
            _ajaxSource.ReloadElement = elementId;
            _ajaxSource.ResetPaging = resetPaging;
            return this;
        }

        private static string Handler(string name)
        {
            if (name == null || !System.Text.RegularExpressions.Regex.IsMatch(name,
                @"^[a-zA-Z_$][a-zA-Z0-9_$]*(\.[a-zA-Z_$][a-zA-Z0-9_$]*)*\z"))
                throw new ArgumentException("Expected a JavaScript function name.", nameof(name));
            return name;
        }

        /// <summary>Set a top-level parameter via a named JavaScript function called on each draw.</summary>
        public DataSourceBuilder Parameter(string name, string functionName)
        {
            if (string.IsNullOrWhiteSpace(name) || name == "__proto__")
                throw new ArgumentException("Invalid parameter name.", nameof(name));
            _ajaxSource.Parameters[name] = Handler(functionName);
            return this;
        }

        /// <summary>Abort the preceding AJAX request when a new one starts.</summary>
        public DataSourceBuilder CancelPrevious(bool enabled = true)
        {
            _ajaxSource.CancelPrevious = enabled;
            return this;
        }

        /// <summary>Set the jQuery AJAX timeout in milliseconds.</summary>
        public DataSourceBuilder Timeout(int milliseconds)
        {
            if (milliseconds <= 0) throw new ArgumentOutOfRangeException(nameof(milliseconds));
            _ajaxSource.Timeout = milliseconds;
            return this;
        }

        /// <summary>Handle failed requests with a named function receiving xhr, status and error.</summary>
        public DataSourceBuilder OnError(string functionName)
        {
            _ajaxSource.ErrorHandler = Handler(functionName);
            return this;
        }

        private readonly AjaxSource _ajaxSource;

        internal DataSourceBuilder(AjaxSource ajaxSource)
        {
            _ajaxSource = ajaxSource;
        }

        /// <summary>
        /// Set data source URL.
        /// </summary>
        /// <param name="url"></param>
        public DataSourceBuilder URL(string url)
        {
            _ajaxSource.Url = url;
            return this;
        }

        /// <summary>
        /// Set Ajax Http method.
        /// </summary>
        /// <param name="method"></param>
        /// <returns></returns>
        public DataSourceBuilder Method(string method)
        {
            _ajaxSource.Type = method;
            return this;
        }

        /// <summary>
        /// Passing additional data to action set name of javascript function.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public DataSourceBuilder Data(string data)
        {
            _ajaxSource.Data = data;
            return this;
        }

        /// <summary>
        /// Set naming convention strategy. If not set uses default.
        /// </summary>
        /// <param name="convention"></param>
        /// <returns></returns>
        public DataSourceBuilder Naming(Convention convention)
        {
            _ajaxSource.Convention = convention;
            return this;
        }
    }
}
