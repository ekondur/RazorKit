// Adapt the documentation previews without changing the copyable chart options.
(() => {
    const motion = matchMedia("(prefers-reduced-motion: reduce)");
    const legends = new WeakMap();
    function palette() {
        const dark = document.body.dataset.mdColorScheme === "slate";
        Chart.defaults.color = dark ? "#d2d9eb" : "#42506a";
        Chart.defaults.borderColor = dark ? "#ffffff30" : "#38456726";
    }
    palette();
    Chart.register({
        id: "razorkitPreview",
        beforeInit(chart) {
            if (motion.matches || chart.canvas.closest(".rk-home")) chart.options.animation = false;
        },
        afterInit(chart) {
            const canvas = chart.canvas;
            canvas.setAttribute("role", "img");
            // Give assistive technology the data behind the canvas, including XY points.
            const labels = chart.data.labels || [];
            const summary = chart.data.datasets.map(ds => ds.label + ". " + ds.data.map((v, i) => {
                if (typeof v === "object" && v) return Object.entries(v).map(([k, n]) => k + " " + n).join(", ");
                return (labels[i] || i + 1) + ": " + v;
            }).join("; ")).join(". ");
            if (!canvas.hasAttribute("aria-label")) canvas.setAttribute("aria-label", summary);

            // Keep the canvas in its own responsive container. Native buttons are
            // keyboard alternatives to Chart.js legend hit targets.
            const frame = document.createElement("div");
            frame.className = "rk-plot";
            canvas.before(frame);
            frame.append(canvas);
            const controls = document.createElement("div");
            controls.className = "rk-series";
            frame.after(controls);
            legends.set(chart, controls);
            if (chart.options.animations?.tension?.loop && !motion.matches) {
                const pause = document.createElement("button");
                pause.type = "button";
                pause.textContent = "Pause animation";
                pause.onclick = () => {
                    const loop = chart.options.animations.tension.loop;
                    chart.stop();
                    chart.options.animations.tension.loop = !loop;
                    if (!loop) chart.update();
                    pause.textContent = loop ? "Resume animation" : "Pause animation";
                };
                controls.after(pause);
                pause.className = "rk-pause";
            }
        },
        afterUpdate(chart) {
            const controls = legends.get(chart);
            const items = chart.legend?.legendItems || [];
            if (!controls.childElementCount) {
                items.forEach((item, index) => {
                    const button = document.createElement("button");
                    button.type = "button";
                    button.textContent = item.text;
                    button.onclick = () => {
                        const legend = chart.legend;
                        legend.options.onClick.call(legend, null, legend.legendItems[index], legend);
                    };
                    controls.append(button);
                });
            }
            items.forEach((item, index) =>
                controls.children[index]?.setAttribute("aria-pressed", String(!item.hidden)));
        }
    });
    function refresh() {
        palette();
        for (const chart of Object.values(Chart.instances)) {
            chart.stop();
            // Chart.js resolves scale defaults when it first builds each axis.
            for (const scale of Object.values(chart.options.scales)) {
                scale.ticks.color = Chart.defaults.color;
                scale.grid.color = Chart.defaults.borderColor;
                scale.border.color = Chart.defaults.borderColor;
                if (scale.pointLabels) scale.pointLabels.color = Chart.defaults.color;
                if (scale.angleLines) scale.angleLines.color = Chart.defaults.borderColor;
            }
            if (chart.legend) chart.options.plugins.legend.labels.color = Chart.defaults.color;
            if (motion.matches) chart.options.animation = false;
            chart.update(chart.options.animations?.tension?.loop && !motion.matches ? undefined : "none");
        }
    }
    new MutationObserver(refresh).observe(document.body, {
        attributes: true, attributeFilter: ["data-md-color-scheme"]
    });
    motion.addEventListener("change", refresh);
})();
