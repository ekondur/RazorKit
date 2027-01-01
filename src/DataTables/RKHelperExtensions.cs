#if NETCOREAPP
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Html;
#else
using System.Web.Mvc;
#endif

using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using RazorKit.DataTables.Builders;
using System.Linq;
using RazorKit.DataTables.Models;

namespace RazorKit
{
    /// <summary>
    /// RazorKit Html helper extension.
    /// </summary>
    public static partial class RKHelperExtensions
    {
        /// <summary>
        /// Datatable Configuration.
        /// </summary>
        /// <param name="htmlHelper"></param>
        /// <returns></returns>

#if NETCOREAPP
        public static DatatableBuilder<T> DataTable<T>(this IHtmlHelper htmlHelper) where T : class
#else
        public static DatatableBuilder<T> DataTable<T>(this HtmlHelper htmlHelper) where T : class
#endif
        {
            return new DatatableBuilder<T>();
        }

        /// <summary>
        /// Render both html and script
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="builder"></param>
        /// <returns></returns>
#if NETCOREAPP
        public static IHtmlContent Render<T>(this DatatableBuilder<T> builder)
#else
        public static MvcHtmlString Render<T>(this DatatableBuilder<T> builder)
#endif
        {
            var table = PrepareTable(builder.Datatable);
            var output = RenderHtmlString(table) + "\n" + RenderScriptString(table);
#if NETCOREAPP
            return new HtmlString(output);
#else
            return new MvcHtmlString(output);
#endif
        }

        /// <summary>
        /// Render only script
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="builder"></param>
        /// <returns></returns>

#if NETCOREAPP
        public static IHtmlContent RenderScript<T>(this DatatableBuilder<T> builder) 
#else
        public static MvcHtmlString RenderScript<T>(this DatatableBuilder<T> builder)
#endif
        {
            var script = RenderScriptString(PrepareTable(builder.Datatable));
#if NETCOREAPP
            return new HtmlString(script);
#else
            return new MvcHtmlString(script);
#endif
        }

        /// <summary>
        /// Render only html 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="builder"></param>
        /// <returns></returns>

#if NETCOREAPP
        public static IHtmlContent RenderHtml<T>(this DatatableBuilder<T> builder)
#else
        public static MvcHtmlString RenderHtml<T>(this DatatableBuilder<T> builder)
#endif
        {
            var html = RenderHtmlString(PrepareTable(builder.Datatable));
#if NETCOREAPP
            return new HtmlString(html);
#else
            return new MvcHtmlString(html);
#endif
        }

        private static DatatableJs PrepareTable(DatatableJs source)
        {
            var table = source.CopyForRender();
            RenderCommands(table);
            RenderCommandGroup(table);
            RenderDataNames(table);
            return table;
        }

        private static string RenderHtmlString(DatatableJs table)
        {
            return $@"
                    <table id=""{table.Name}"" class=""{table.Style}"" style=""width:100%"">
                        <thead>
                            <tr>
                                {string.Join("\n", table.Columns.Select(a => string.Format("<th>{0}</th>", a.Title)))}
                            </tr>
                        </thead>
                    </table>";
        }

        private static readonly Lazy<string> ColumnFiltersScript = new Lazy<string>(() =>
        {
            using (var reader = new System.IO.StreamReader(typeof(DatatableJs).Assembly
                .GetManifestResourceStream("RazorKit.DataTables.ColumnFilters.js")))
                return reader.ReadToEnd();
        });

        private static string AjaxEvents(DatatableJs table, JsonSerializerSettings settings)
        {
            var ajax = table.Ajax;
            if (ajax == null || (ajax.ReloadElement == null && ajax.ErrorHandler == null)) return string.Empty;
            var config = JsonConvert.SerializeObject(new
            {
                id = table.Name, source = ajax.ReloadElement, reset = ajax.ResetPaging, handleError = ajax.ErrorHandler != null
            }, settings);
            return @"(function(config) {
                const table = $(document.getElementById(config.id));
                const input = config.source && document.getElementById(config.source);
                const refresh = () => table.DataTable().ajax.reload(null, config.reset);
                const handled = (event, settings, json) => json === null ? true : undefined;
                if (input) input.addEventListener('change', refresh);
                if (config.handleError) table.on('xhr.dt', handled);
                table.one('destroy.dt', function() {
                    if (input) input.removeEventListener('change', refresh);
                    table.off('xhr.dt', handled);
                });
            })(" + config + ");";
        }

        private static string RenderScriptString(DatatableJs table)
        {
            if (table.Ajax != null)
            {
                table.Ajax.Data = GetDataStr(table);
                var ajax = table.Ajax;
                if (ajax.CancelPrevious || ajax.ErrorHandler != null)
                {
                    var cancel = ajax.CancelPrevious ? "if (previous && previous.readyState !== 4) previous.abort(); previous = xhr;" : "";
                    var fail = ajax.ErrorHandler == null ? "" :
                        "xhr.fail(function(x, status, error) { if (status !== 'abort') " + ajax.ErrorHandler + "(x, status, error); });";
                    ajax.BeforeSend = "(function(){ var previous; return function(xhr) { " + cancel + fail + " }; })()";
                }
            }

            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                ContractResolver = new DefaultContractResolver { NamingStrategy = new CamelCaseNamingStrategy() },
                StringEscapeHandling = StringEscapeHandling.EscapeHtml
            };

            var events = AjaxEvents(table, settings);
            var options = JsonConvert.SerializeObject(table, Formatting.Indented, settings);
            var controls = table.Columns.Where(c => c.Filter != null).Select(c => new
            {
                c.Data, c.Title, c.Filter.Kind, c.Filter.Options, c.Filter.ElementId
            }).ToArray();
            if (controls.Length > 0)
            {
                if (table.Searching == false && table.ServerSide != true)
                    throw new InvalidOperationException("Local column filters require DataTables searching.");
                var config = JsonConvert.SerializeObject(new { table.Name, table.ClearFiltersText, controls }, settings);
                return $"<script>{events}({ColumnFiltersScript.Value})({config}, {options});</script>";
            }

            return $@"
            <script>
                {events}$('#{table.Name}').DataTable(
                        {options}
                );
            </script>";
        }

        private static string GetDataStr(DatatableJs table)
        {
            var callback = table.Ajax.Data;
            var parameters = table.Ajax.Parameters;
            if (table.Filters.Count == 0 && string.IsNullOrEmpty(callback) && parameters.Count == 0) return null;

            var filters = table.Filters.Count == 0 ? string.Empty : "d.filters = " +
                JsonConvert.SerializeObject(table.Filters, new JsonSerializerSettings
                {
                    StringEscapeHandling = StringEscapeHandling.EscapeHtml
                }) + ";";
            var data = string.IsNullOrEmpty(callback) ? string.Empty : $"d.data = {callback}();";
            foreach (var pair in parameters)
            {
                var key = JsonConvert.ToString(pair.Key, '"', StringEscapeHandling.EscapeHtml);
                data += $"d[{key}] = {pair.Value}(d);";
            }
            return $"function (d) {{ {filters} {data} }}";
        }

        private static void RenderCommands(DatatableJs datatable)
        {
            foreach (var command in datatable.Commands)
            {
                datatable.Columns.Add(new Column
                {
                    Orderable = false,
                    Searchable = false,
                    Width = command.Width,
                    DefaultContent = $"<button class=\"{command.BtnClass}\" onclick=\"{command.OnClick}(this)\"><i class=\"{command.IconClass}\"></i>{command.Text}</button>"
                });
            }
        }

        private static void RenderCommandGroup(DatatableJs datatable)
        {
            if (datatable.CommandGroup == null)
            {
                return;
            }

            datatable.Columns.Add(new Column
            {
                Orderable = false,
                Searchable = false,
                Width = datatable.CommandGroup.Width,
                DefaultContent = $@"<div class=""btn-group"">
                        <button type=""button"" class=""{datatable.CommandGroup.BtnClass} dropdown-toggle"" data-toggle=""dropdown"" data-bs-toggle=""dropdown"" aria-haspopup=""true"" aria-expanded=""false"">
                            {datatable.CommandGroup.Text ?? ""} <span class=""{datatable.CommandGroup.IconClass}""></span>
                        </button>
                        <div class=""dropdown-menu"">
                        {string.Join(Environment.NewLine,
                    datatable.CommandGroup.Items.Select(a => $@"<a class=""dropdown-item"" href=""#"" onclick=""{a.OnClick}();return false;"">{a.Text}</a>"))}
                        </div>
                    </div>"
            });
        }

        private static void RenderDataNames(DatatableJs datatable)
        {
            var camelCase = new CamelCaseNamingStrategy();
            foreach (var column in datatable.Columns.Where(x => !string.IsNullOrEmpty(x.Data)))
            {
                switch (datatable.Ajax?.Convention ?? Convention.CamelCase)
                {
                    case Convention.CamelCase:
                        column.Data = camelCase.GetPropertyName(column.Data, false);
                        break;
                    case Convention.PascalCase:
                        column.Data = char.ToUpperInvariant(column.Data[0]) + column.Data.Substring(1);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
