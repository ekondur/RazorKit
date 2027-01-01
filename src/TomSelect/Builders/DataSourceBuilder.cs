using System;
using System.Collections.Generic;

namespace RazorKit.TomSelect.Builders
{
    /// <summary>Builds a fetch-based data source; responses may be arrays or nested result envelopes.</summary>
    public sealed class DataSourceBuilder
    {
        private bool _cancelPrevious;
        private int _timeout;
        private int _cache;

        /// <summary>Cancel pending loads and discard their responses when another search starts.</summary>
        public DataSourceBuilder CancelPrevious(bool enabled = true) { _cancelPrevious = enabled; return this; }

        /// <summary>Limit the duration of a load in milliseconds.</summary>
        public DataSourceBuilder Timeout(int milliseconds)
        {
            if (milliseconds <= 0) throw new ArgumentOutOfRangeException(nameof(milliseconds));
            _timeout = milliseconds;
            return this;
        }

        /// <summary>Cache successful GET results per control for the given number of milliseconds.</summary>
        public DataSourceBuilder Cache(int milliseconds)
        {
            if (milliseconds <= 0) throw new ArgumentOutOfRangeException(nameof(milliseconds));
            _cache = milliseconds;
            return this;
        }

        private string _next;
        /// <summary>Read a same-origin next-page URL from a response field. Automatically enables the VirtualScroll plugin.</summary>
        public DataSourceBuilder NextUrlField(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Missing field path.", nameof(path));
            _next = path;
            return this;
        }

        private string _url;
        private string _method = "GET";
        private string _query = "q";
        private string _results;
        private string _groups;
        private string _credentials = "same-origin";
        private int _minimum = 1;
        private readonly Dictionary<string, string> _headers = new Dictionary<string, string>();
        private readonly Dictionary<string, object> _parameters = new Dictionary<string, object>();
        private JavaScript _transform;
        private JavaScript _error;

        /// <summary>Sets the endpoint URL.</summary>
        public DataSourceBuilder Url(string value) { _url = value; return this; }
        /// <summary>Sets GET or POST. POST sends JSON.</summary>
        public DataSourceBuilder Method(string value)
        {
            value = value?.ToUpperInvariant();
            if (value != "GET" && value != "POST") throw new ArgumentException("Use GET or POST.", nameof(value));
            _method = value; return this;
        }
        /// <summary>Sets the query parameter/property name.</summary>
        public DataSourceBuilder QueryParameter(string value) { _query = value; return this; }
        /// <summary>Sets a dot-separated response path to the options array.</summary>
        public DataSourceBuilder ResultsField(string value) { _results = value; return this; }
        /// <summary>Sets a dot-separated response path to an optional groups array.</summary>
        public DataSourceBuilder OptgroupsField(string value) { _groups = value; return this; }
        /// <summary>Sets the minimum input length before loading.</summary>
        public DataSourceBuilder MinimumQueryLength(int value)
        {
            if (value < 0) throw new ArgumentOutOfRangeException(nameof(value));
            _minimum = value; return this;
        }
        /// <summary>Sets a request header, for example an antiforgery token header.</summary>
        public DataSourceBuilder Header(string name, string value) { _headers[name] = value; return this; }
        /// <summary>Adds a JSON value or a trusted JavaScript expression evaluated for each request.</summary>
        public DataSourceBuilder Parameter(string name, object value) { _parameters[name] = value; return this; }
        /// <summary>Sets fetch credentials: omit, same-origin or include.</summary>
        public DataSourceBuilder Credentials(string value)
        {
            if (value != "omit" && value != "same-origin" && value != "include") throw new ArgumentException("Invalid fetch credentials.", nameof(value));
            _credentials = value; return this;
        }
        /// <summary>Transforms the server response before extracting options and groups.</summary>
        public DataSourceBuilder Transform(string expression) { _transform = new JavaScript(expression); return this; }
        /// <summary>Handles fetch/response errors after releasing the loading state.</summary>
        public DataSourceBuilder OnError(string expression) { _error = new JavaScript(expression); return this; }

        internal void Apply(TomSelectBuilder owner)
        {
            if (string.IsNullOrWhiteSpace(_url)) throw new InvalidOperationException("A data source URL is required.");
            if (string.IsNullOrWhiteSpace(_query)) throw new InvalidOperationException("A query parameter name is required.");
            if (_cache > 0 && _method != "GET") throw new InvalidOperationException("Caching requires GET.");
            if (_next != null)
            {
                if (_method != "GET") throw new InvalidOperationException("Virtual scrolling requires GET.");
                owner.FirstUrl("function(){return " + ScriptJson.Serialize(_url) + ";}");
            }
            owner.RequiresVirtualScroll = _next != null;
            var config = ScriptJson.Serialize(new { next = _next, url = _url, method = _method, query = _query, results = _results, groups = _groups, credentials = _credentials, headers = _headers, parameters = _parameters });
            var transform = _transform == null ? "null" : _transform.Expression;
            var error = _error == null ? "null" : _error.Expression;
            owner.ShouldLoad("function(query){return query.length >= " + _minimum + ";}");
            var options = ScriptJson.Serialize(new { cancel = _cancelPrevious, timeout = _timeout, cache = _cache });
            owner.Load(@"function(query, callback) {
                var self = this, config, transform = " + transform + @", onError = " + error + @";
                const options = " + options + @";
                const state = self.rkRequests || (self.rkRequests = {cache: new Map()});
                if (options.cancel && state.active) state.active.abort();
                const controller = new AbortController();
                if (options.cancel) state.active = controller;
                let timer, cacheKey, pendingCache, timedOut = false;
                const cancelled = new Promise((resolve, reject) => {
                    controller.signal.addEventListener('abort', () => reject(new Error(timedOut ? 'Tom Select request timed out' : 'Cancelled')));
                });
                if (options.timeout) timer = setTimeout(() => { timedOut = true; controller.abort(); }, options.timeout);
                const load = Promise.resolve().then(function() {
                    config = " + config + @";
                    var url = new URL(config.next ? self.getUrl(query) : config.url, document.baseURI);
                    var data = Object.assign({}, config.parameters);
                    data[config.query] = query;
                    var request = { method: config.method, credentials: config.credentials, headers: config.headers };
                    if (config.method === 'GET') {
                        Object.keys(data).forEach(function(key) { url.searchParams.set(key, data[key]); });
                    } else {
                        request.headers = Object.assign({'Content-Type': 'application/json'}, config.headers);
                        request.body = JSON.stringify(data);
                    }
                    request.signal = controller.signal;
                    cacheKey = url.href;
                    const hit = options.cache && state.cache.get(cacheKey);
                    if (hit && hit.until > Date.now()) return JSON.parse(hit.json);
                    return fetch(url.toString(), request).then(function(response) {
                        if (!response.ok) throw new Error('Tom Select request failed: ' + response.status);
                        return response.json().then(data => {
                            if (options.cache) pendingCache = JSON.stringify(data);
                            return data;
                        });
                    });
                }).then(function(data) {
                    return transform ? transform.call(self, data, query) : data;
                }).then(function(data) {
                    if (controller.signal.aborted) return;
                    function read(path) { return path ? path.split('.').reduce(function(value, key) { return value == null ? undefined : value[key]; }, data) : data; }
                    var options = read(config.results), groups = config.groups ? read(config.groups) : undefined;
                    if (!Array.isArray(options) || (groups !== undefined && !Array.isArray(groups))) throw new Error('Tom Select response must contain arrays.');
                    if (config.next) {
                        var next = read(config.next);
                        if (next) {
                            if (typeof next !== 'string') throw new Error('Expected next page URL.');
                            var page = new URL(next, document.baseURI);
                            if (page.origin !== new URL(config.url, document.baseURI).origin) throw new Error('Unexpected page origin.');
                            next = page.href;
                        }
                        self.setNextUrl(query, next || false);
                    }
                    return {options: options, groups: groups};
                });
                function finish() {
                    clearTimeout(timer);
                    if (state.active === controller) state.active = null;
                }
                Promise.race([load, cancelled]).then(function(result) {
                    finish();
                    if (controller.signal.aborted) { callback(); return; }
                    if (options.cache) {
                        delete self.loadedSearches[query];
                        if (pendingCache) {
                            if (state.cache.size >= 50) state.cache.delete(state.cache.keys().next().value);
                            state.cache.set(cacheKey, {json: pendingCache, until: Date.now() + options.cache});
                        }
                    }
                    callback(result.options, result.groups);
                }, function(error) {
                    finish();
                    if (controller.signal.aborted && !timedOut) {
                        delete self.loadedSearches[query];
                        callback();
                        return;
                    }
                    if (config && config.next && self.clearPagination) self.clearPagination();
                    delete self.loadedSearches[query];
                    callback();
                    if (onError) onError.call(self, error, query);
                });
            }");
        }
    }
}
