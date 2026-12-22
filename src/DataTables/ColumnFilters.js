function (config, options) {
    const table = document.getElementById(config.name);
    const bar = document.createElement('div');
    bar.className = 'rk-column-filters';
    table.before(bar);
    let timer;

    function field(title, tag) {
        const label = document.createElement('label');
        label.textContent = title + ' ';
        const control = document.createElement(tag);
        label.append(control);
        bar.append(label);
        return control;
    }

    function refresh(event) {
        clearTimeout(timer);
        if (event.target.tagName === 'SELECT') redraw();
        else timer = setTimeout(redraw, options.searchDelay ?? 300);
    }

    const filters = config.controls.map(c => {
        const range = c.kind === 'date' || c.kind === 'number';
        const select = c.kind === 'multi' || c.kind === 'enum' || c.kind === 'boolean';
        let inputs;
        if (c.elementId) {
            const source = document.getElementById(c.elementId);
            if (!source || source.tagName !== 'SELECT') throw new Error('Missing select ' + c.elementId);
            inputs = [source];
        } else if (select) {
            const el = field(c.title, 'select');
            el.multiple = c.kind === 'multi';
            if (!el.multiple) el.add(new Option('All', ''));
            const choices = c.options || [{ label: 'True', value: 'true' }, { label: 'False', value: 'false' }];
            choices.forEach(o => el.add(new Option(o.label, o.value)));
            inputs = [el];
        } else {
            inputs = (range ? [' from', ' to'] : ['']).map(suffix => {
                const el = field(c.title + suffix, 'input');
                el.type = c.kind;
                if (c.kind === 'number') el.step = 'any';
                return el;
            });
        }
        const event = select ? 'change' : 'input';
        inputs.forEach(el => el.addEventListener(event, refresh));
        return { ...c, inputs, range, event };
    });

    function active() {
        const result = [];
        for (const { data: Field, inputs: [first, last], kind, range } of filters) {
            const Value = first.value;
            if (kind === 'multi') {
                const Values = Array.from(first.selectedOptions, o => o.value).filter(Boolean);
                if (Values.length) result.push({ Field, Operand: 'In', Values });
            } else if (range) {
                if (Value) result.push({ Field, Operand: 'GreaterThanOrEqual', Value });
                if (last.value && kind === 'date') {
                    // Use an exclusive upper bound so timestamps throughout the final day match.
                    const end = last.valueAsDate;
                    end.setUTCDate(end.getUTCDate() + 1);
                    result.push({ Field, Operand: 'LessThan', Value: end.toISOString().slice(0, 10) });
                } else if (last.value) {
                    result.push({ Field, Operand: 'LessThanOrEqual', Value: last.value });
                }
            } else if (Value) {
                result.push({ Field, Operand: kind === 'text' ? 'Contains' : 'Equal', Value });
            }
        }
        return result;
    }

    function matches(row, { Field, Operand, Value, Values }) {
        const raw = row[Field];
        if (raw == null) return false;
        const text = String(raw);
        switch (Operand) {
            case 'In': return Values.includes(text);
            case 'Contains': return text.includes(Value);
            case 'Equal': return text === Value;
            case 'GreaterThanOrEqual': return raw >= Value;
            case 'LessThanOrEqual': return raw <= Value;
            case 'LessThan': return raw < Value;
        }
    }

    let terms = active();
    if (options.serverSide) {
        const original = options.ajax.data;
        options.ajax.data = d => {
            if (original) original(d);
            d.filters = (d.filters || []).concat(terms);
        };
    }
    const api = $(table).DataTable(options);

    function redraw() {
        terms = active();
        api.draw();
    }
    if (!options.serverSide) {
        api.search.fixed('razorkit', (_, row) => terms.every(term => matches(row, term)));
        if (terms.length) api.draw();
    }

    const clear = document.createElement('button');
    clear.type = 'button';
    clear.textContent = config.clearFiltersText;
    bar.append(clear);
    clear.addEventListener('click', () => {
        clearTimeout(timer);
        filters.forEach(f => f.inputs.forEach(el => {
            if (el.tomselect) el.tomselect.clear(true);
            else el.value = '';
        }));
        terms = [];
        api.search('').columns().search('');
        api.draw();
    });
    api.on('destroy', () => {
        clearTimeout(timer);
        filters.forEach(f => f.inputs.forEach(el => el.removeEventListener(f.event, refresh)));
        bar.remove();
    });
}
