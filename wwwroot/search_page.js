
function escapeHTML(unsafe) {
    return unsafe.replace(
        /[\u0000-\u002F\u003A-\u0040\u005B-\u0060\u007B-\u00FF]/g,
        c => '&#' + ('000' + c.charCodeAt(0)).slice(-4) + ';'
    )
}

function dictToURI(dict) {
    var str = [];
    for (var p in dict) {
        str.push(encodeURIComponent(p) + "=" + encodeURIComponent(dict[p]));
    }
    return str.join("&");
}

function getPathComponents() {
    const u = new URL(window.location.href);
    const pn = u.pathname;
    const l = pn.split("/");
    console.log(l);
    l.shift();
    console.log("res", l);
    return l;
}

function setBackground(color) {
    document.body.style.background = color;
}

function SimpleColumn(c) {
    this.name = c;
    this.header = c;
}



SimpleColumn.prototype = {
    name: "",
    getval(row) {
        return row[this.name];
    }
}

function LinkColumn(header, fun) {
    this.header = header;
    this.fun = fun;
}

LinkColumn.prototype = {
    getval(row) {
        const v = this.fun(row);
        return { html: '<a href="' + encodeURI(v.url) + '">' + escapeHTML(v.text) + '</a>' };
    }
}

function spec_to_column(spec) {
    if (typeof spec == "string") {
        return new SimpleColumn(spec);
    }
    if (Array.isArray(spec) && spec.length == 2 && typeof spec[0] == "string" && typeof spec[1] == "string") {
        const c = new SimpleColumn(spec[0]);
        c.header = spec[1];
        return c;
    }
    if (spec === null || spec === undefined) {
        throw new Error("null or undefined column spec");
    }
    if (typeof spec == "object") {
        return spec;
    }
    throw new Error("unknown column spec: " + spec);
}



function create_table(columns) {
    const real_columns = columns.map(spec_to_column);
    const t = document.createElement("table");
    const h = document.createElement("thead");
    t.appendChild(h);
    const thr = document.createElement("tr");
    h.appendChild(thr);

    for (const c of real_columns) {
        const th = document.createElement("th");
        th.textContent = "" + c.header;
        thr.appendChild(th);
    }
    const tb = document.createElement("tbody");
    t.appendChild(tb);
    shadow.appendChild(t);



}

function fill_table(columns, data) {
    const tb = shadow.querySelector("tbody");
    tb.innerHTML = "";
    const real_columns = columns.map(spec_to_column);
    for (const row of data) {
        const trd = document.createElement("tr");
        tb.appendChild(trd);
        for (const c of real_columns) {
            const td = document.createElement("td");
            const v = c.getval(row);
            if (v === null) {
                td.textContent = "d";
            } else if (v === undefined) {
                td.textContent = "<undefined>";
            } else if (typeof v == "object") {
                const x = v.html;
                if (x === undefined) {
                    td.textContent = "" + v;
                } else {
                    td.innerHTML = x;
                }
            } else {
                td.textContent = "" + v;
            }
            trd.appendChild(td);
        }
    }
}

function get_search_parameters() {
    const fs = document.querySelectorAll("form");
    if (fs.length != 1) {
        throw new Error("no form element found");
    }
    const f = fs[0];
    const inputs = f.querySelectorAll("input");
    const res = {};
    for (const input of inputs) {
        if (input.type == "checkbox") {
            res[input.name] = input.checked? "1": "0";
        } else {
            res[input.name] = input.value;
        }
    }
    return res;
}

function fill_search_parameters() {
    const fs = document.querySelectorAll("form");
    if (fs.length != 1) {
        throw new Error("no form element found");
    }
    const u = new URL(window.location.href);
    const sp = u.searchParams;
    const inputs = document.querySelectorAll("input");
    for (const input of inputs) {
        const v = sp.get(input.name);
        if (input.type == "checkbox") {
            input.checked = (v == "1");
        } else {
            if (v) {
                input.value = v;
            }
        }
    }
}

const config = {};

var tablediv;
var shadow;
var table_stylesheet;

function init_search_page(obj) {
    if (obj.service) {
        config.service = obj.service;
    } else {
        throw new Error("service parameter is missing");
    }
    if (obj.columns) {
        config.columns = obj.columns;
    } else {
        throw new Error("columns parameter is missing");
    }
    config.curry = obj.curry || {};

    const fs = document.querySelectorAll("form");
    if (fs.length != 1) {
        throw new Error("no form element or too many found");
    }
    fs[0].onsubmit = async function (event) { event.preventDefault(); await exec_query(); };
    fill_search_parameters();

    const d = document.getElementById("tablediv");
    if (!d) {
        throw new Error("no table div found");
    }
    tablediv = d;
    tablediv.innerHTML = "";
    shadow = tablediv.attachShadow({ mode: "open" });
    create_table(config.columns);

    const sheet = new CSSStyleSheet();
    table_stylesheet = sheet;
    sheet.replaceSync("table {border-collapse: collapse; border: 2px solid;}");
    sheet.insertRule("td { border: 1px solid; padding: 2px 2px; }");
    sheet.insertRule("th { border: 1px solid; padding: 2px 2px;}");
    shadow.adoptedStyleSheets = [sheet];
}


async function exec_query() {
    const args = get_search_parameters();
    const all_args = { ...args, ...config.curry };
    const sp = new URLSearchParams(args);
    history.replaceState(null, "", "?" + sp);
    const data = await call_backend(config.service, all_args);
    fill_table(config.columns, data);
}

async function call_backend(service, args) {
    const rawResponse = await fetch(service, {
        method: 'POST',
        headers: {
            'Accept': 'application/json',
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(args)
    });
    const content = await rawResponse.json();
    return content; //JSON.parse(content);
}



export {
    create_table, get_search_parameters, fill_search_parameters, init_search_page,
    dictToURI,
    LinkColumn,
    getPathComponents,
    setBackground
};
