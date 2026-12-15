(function (contracts) {
  "use strict";
  const { defaults, byRoot } = contracts;
  const own = (object, key) => Object.prototype.hasOwnProperty.call(object, key);
  const object = value => value !== null && typeof value === "object" && !Array.isArray(value);
  const encode = text => encodeURIComponent(text).replace(/[!'()*]/g, c => "%" + c.charCodeAt(0).toString(16).toUpperCase());
  const options = values => {
    const pairs = new Map();
    for (const [key, value] of Object.entries(values)) {
      if (value === undefined) continue;
      const name = /^[$@]/.test(key) ? key : "$" + key;
      if (!/^[$@][a-zA-Z0-9_]+$/.test(name) || name === "@x" || pairs.has(name))
        throw new TypeError("Invalid, reserved or duplicate option " + name);
      pairs.set(name, name + "=" + encode(String(value)));
    }
    return [...pairs.values()].join("&");
  };

  // Preserve decimal tokens and unsafe integers before JSON.parse can round them.
  function parse(text) {
    const tokens = /"(?:[^"\\]|\\.)*"|-?(?:0|[1-9]\d*)(?:\.\d+)?(?:[eE][+-]?\d+)?/g;
    return JSON.parse(text.replace(tokens, token =>
      token[0] === '"' || (!/[.eE]/.test(token) && Number.isSafeInteger(Number(token))) ? token : JSON.stringify(token)));
  }

  function numeric(type, value) {
    const text = String(value);
    if (type === "Decimal") {
      if (typeof value !== "string" || !/^-?(0|[1-9]\d*)(\.\d{1,28})?$/.test(text) ||
          BigInt(text.replace(/[-.]/g, "")) > 79228162514264337593543950335n)
        throw new TypeError("Use an exact Decimal string");
    } else {
      const bits = Number(type.slice(3));
      if (!(typeof value === "string" || typeof value === "bigint" || Number.isSafeInteger(value)) ||
          !/^-?(0|[1-9]\d*)$/.test(text) || BigInt.asIntN(bits, BigInt(text)) !== BigInt(text))
        throw new TypeError("Invalid " + type + " (use a string for large integers)");
    }
    return text;
  }

  class RequestError extends Error {
    constructor(message, info, payload, cause) {
      super(message);
      this.name = "OpcenterRequestError";
      const detail = payload?.error ?? payload?.Error ?? payload;
      this.code = detail?.code ?? detail?.ErrorCode;
      this.detail = detail?.message?.value ?? detail?.message ?? detail?.ErrorMessage;
      Object.assign(this, info, { payload, cause });
    }
  }

  function observe(callback, event) {
    try { callback?.(Object.freeze({ ...event })); } catch { /* Logging cannot change delivery. */ }
  }

  function wait(promise, signal) {
    signal.throwIfAborted();
    return new Promise((resolve, reject) => {
      const abort = () => reject(signal.reason);
      signal.addEventListener("abort", abort, { once: true });
      promise.then(resolve, reject).finally(() => signal.removeEventListener("abort", abort));
    });
  }

  function serviceRoot(origin, plant) {
    return origin + "/sit-svc/" + (plant ? encode(plant) + "/" : "") + "Application/";
  }

  function connection({ baseUrl, plantId = "", accessToken, getAccessToken, retryUnauthorized = false,
                        timeoutMs = 30000, onSending, onCompleted }) {
    const address = baseUrl.trim();
    const base = new URL(address.includes("://") ? address : "https://" + address);
    const plant = plantId.trim();
    if (!/^https?:$/.test(base.protocol) || base.username || base.password || base.pathname !== "/" ||
        base.search || base.hash || /[\\/]/.test(plant) || plant === "." || plant === "..")
      throw new TypeError("Expected HTTP(S) origin and single plant segment");
    if (accessToken && getAccessToken) throw new TypeError("Choose a single token source");
    const root = serviceRoot(base.origin, plant);
    let current = accessToken ? { token: accessToken } : null, pending, refresh = false;
    function acquire() {
      if (current) return Promise.resolve(current);
      if (typeof getAccessToken !== "function") throw new TypeError("Supply a bearer token or provider");
      pending ??= Promise.resolve().then(() => getAccessToken({ refresh })).then(token => {
        if (typeof token !== "string" || !token.trim()) throw new TypeError("Empty bearer token");
        refresh = false;
        return current = { token };
      }).finally(() => { pending = null; });
      return pending;
    }

    async function send(url, body, settings = {}) {
      const method = body === undefined ? "GET" : "POST";
      const controller = new AbortController(), signal = controller.signal;
      const abort = () => controller.abort(settings.signal.reason);
      settings.signal?.throwIfAborted();
      const timeout = settings.timeoutMs ?? timeoutMs;
      if (!Number.isInteger(timeout) || timeout < 0 || timeout > 2147483647) throw new RangeError("Invalid timeout");
      settings.signal?.addEventListener("abort", abort, { once: true });
      const timer = timeout && setTimeout(() => controller.abort(new DOMException("Timed out", "TimeoutError")), timeout);
      try {
        for (let attempt = 0; ; attempt++) {
          const auth = await wait(acquire(), signal);
          signal.throwIfAborted();
          const headers = { Authorization: "Bearer " + auth.token, Accept: "application/json" };
          if (body !== undefined) headers["Content-Type"] = "application/json";
          const requestId = Array.from(crypto.getRandomValues(new Uint32Array(4)), x => x.toString(16).padStart(8, "0")).join("");
          const info = { method, requestId, url: url.split("?")[0] };
          observe(onSending, info);
          try {
            const response = await fetch(url, { method, headers, body, signal, credentials: "omit", redirect: "error" });
            info.status = response.status;
            if (response.status === 401 && getAccessToken) {
              if (current === auth) {
                current = null;
                refresh = true;
              }
              if (retryUnauthorized && method === "GET" && !attempt) {
                await response.body?.cancel();
                continue;
              }
            }
            const text = await response.text();
            let data;
            try { data = parse(text); }
            catch (error) { if (response.ok) throw new RequestError("Invalid JSON", info, undefined, error); }
            if (!response.ok) throw new RequestError("HTTP " + response.status, info, data);
            if (method === "POST" && typeof data?.Succeeded !== "boolean")
              throw new RequestError("Missing Succeeded", info, data);
            if (method === "GET" && (!Array.isArray(data?.value) || data.error))
              throw new RequestError("Invalid OData collection", info, data);
            return data;
          } catch (error) {
            if (signal.aborted) throw signal.reason;
            if (error instanceof RequestError) throw error;
            throw new RequestError("Transport failure", info, undefined, error);
          } finally {
            observe(onCompleted, info);
          }
        }
      } finally {
        clearTimeout(timer);
        settings.signal?.removeEventListener("abort", abort);
      }
    }
    return { root, send };
  }

  function size(n, minimum = 0) {
    if (!Number.isInteger(n) || n < minimum || n > 2147483647) throw new RangeError("Invalid page limit");
    return n;
  }

  const fieldTypes = new Set(["String", "Guid", "Boolean", "Int16", "Int32", "Int64", "Decimal",
    "DateTimeOffset", "TimeSpan", "Base64", "JsonElement"]);

  // Compile into a temporary group before touching any client state. All route
  // segments are identifiers; extensions cannot supply URLs or transport options.
  function compileApp(definition, apps) {
    function check(value, allowed, label) {
      if (!object(value) || ![null, Object.prototype].includes(Object.getPrototypeOf(value)))
        throw new TypeError("Expected an object for " + label);
      for (const key of Object.keys(value))
        if (allowed && !allowed.includes(key)) throw new TypeError("Unknown " + label + " option: " + key);
      return value;
    }
    function identifier(name) {
      if (typeof name !== "string" || !/^[A-Za-z_]\w*$/.test(name) || name in Object.prototype || name === "prototype")
        throw new TypeError("Invalid SDK identifier: " + String(name));
      return name;
    }
    const kinds = ["sets", "commands", "functions"];
    check(definition, ["app", ...kinds], "extension");
    const app = identifier(definition.app);
    if (Object.keys(apps).some(a => a !== app && a.toLowerCase() === app.toLowerCase()))
      throw new TypeError("App name differs only in case: " + app);
    const group = { sets: {}, commands: {}, functions: {} }, models = Object.create(null);

    function model(id, specs, depth = 0) {
      if (depth > 16) throw new TypeError("Field definitions nested too deeply");
      const fields = models[id] = Object.create(null), names = new Set();
      for (const [key, spec] of Object.entries(check(specs, null, id))) {
        const lower = identifier(key).toLowerCase();
        if (names.has(lower)) throw new TypeError("Duplicate field " + key);
        names.add(lower);
        const f = typeof spec === "string" ? { type: spec } :
          check(spec, ["type", "fields", "many", "required", "nav"], id + "." + key);
        for (const flag of ["many", "required", "nav"])
          if (own(f, flag) && typeof f[flag] !== "boolean") throw new TypeError("Invalid " + flag + " for " + key);
        let type = f.type;
        if (own(f, "fields")) {
          if (own(f, "type")) throw new TypeError("Use either type or fields for " + key);
          type = model(id + "." + key, f.fields, depth + 1);
        } else if (!fieldTypes.has(type)) throw new TypeError("Unknown type for " + key);
        fields[key] = { type: type + (f.many ? "[]" : ""), required: f.required, nav: f.nav };
      }
      return id;
    }

    let count = 0;
    for (const kind of kinds) {
      if (!own(definition, kind)) continue;
      const existing = apps[app]?.[kind] ?? {};
      const keys = new Set(Object.keys(existing).map(k => k.toLowerCase()));
      const routes = new Set(kind === "sets" ? Object.values(existing).map(([n]) => n.toLowerCase()) : []);
      for (const [key, spec] of Object.entries(check(definition[kind], null, kind))) {
        const lower = identifier(key).toLowerCase();
        if (keys.has(lower)) throw new TypeError("Duplicate " + kind + " entry: " + app + "." + key);
        keys.add(lower);
        const id = "@" + app + "." + kind + "." + key;
        if (kind === "sets") {
          check(spec, ["name", "fields"], key);
          const name = own(spec, "name") ? identifier(spec.name) : key;
          if (routes.has(name.toLowerCase())) throw new TypeError("Duplicate entity route: " + name);
          routes.add(name.toLowerCase());
          group.sets[key] = [name, model(id + "." + name, spec.fields)];
        } else {
          check(spec, ["input", "output"], key);
          const input = model(id + ".input", own(spec, "input") ? spec.input : {});
          const output = model(id + ".output", own(spec, "output") ? spec.output : {});
          if (kind === "commands" && models[output].Succeeded && models[output].Succeeded.type !== "Boolean")
            throw new TypeError("Succeeded must be Boolean");
          group[kind][key] = [input, output];
        }
        count++;
      }
    }
    if (!count) throw new TypeError("Specify at least one entity set, command or reading function");
    return { app, group, models };
  }

  function endpoints(getClient) {
    const apps = { ...contracts.apps }, schema = Object.create(contracts.schema);
    const client = { apps: {}, registerApp };
    /* DEMO_BINDINGS */

    function scalar(type, value) {
      if (/^(Int16|Int32|Int64|Decimal)$/.test(type)) return numeric(type, value);
      if (type === "JsonElement") return JSON.stringify(value);
      if (type === "Boolean" ? typeof value !== "boolean" : typeof value !== "string")
        throw new TypeError("Expected " + type);
      if (type === "Guid" && !/^[\da-f]{8}-(?:[\da-f]{4}-){3}[\da-f]{12}$/i.test(value))
        throw new TypeError("Invalid Guid");
      if (type === "DateTimeOffset" && (!/^\d{4}-\d\d-\d\dT\d\d:\d\d:\d\d(?:\.\d{1,7})?(?:Z|[+-]\d\d:\d\d)$/.test(value)
          || !Number.isFinite(Date.parse(value)))) throw new TypeError("Expected ISO timestamp with offset");
      if (Array.isArray(schema[type]) && !schema[type].includes(value)) throw new TypeError("Unknown enum value");
      return JSON.stringify(value);
    }

    function serialize(type, value) {
      if (type.endsWith("[]")) {
        if (!Array.isArray(value)) throw new TypeError("Expected " + type);
        return "[" + Array.from(value, item => serialize(type.slice(0, -2), item)).join(",") + "]";
      }
      const fields = schema[type];
      if (!object(fields)) return scalar(type, value);
      if (!object(value)) throw new TypeError("Expected " + type);
      const keys = Object.keys(fields);
      const supplied = new Map();
      for (const [key, input] of Object.entries(value)) {
        const name = keys.find(k => k.toLowerCase() === key.toLowerCase());
        if (!name || supplied.has(name)) throw new TypeError("Unknown or repeated field " + key);
        supplied.set(name, input);
      }
      const pairs = [];
      for (const name of keys) {
        const field = fields[name], input = supplied.get(name);
        if (input == null) {
          if (field.required) throw new TypeError("Missing required field " + name);
          continue;
        }
        pairs.push(JSON.stringify(name) + ":" + serialize(field.type, input));
      }
      return "{" + pairs.join(",") + "}";
    }

    function decode(type, value) {
      if (value == null) return value;
      if (type === "Decimal") return String(value);
      if (type.endsWith("[]") && Array.isArray(value)) return value.map(v => decode(type.slice(0, -2), v));
      if (object(value) && object(schema[type])) {
        for (const [key, field] of Object.entries(schema[type])) {
          if (own(value, key)) value[key] = decode(field.type, value[key]);
        }
      }
      return value;
    }

    function materialize(model, row) {
      if (!object(row)) throw new TypeError("Expected a row");
      decode(model, row);
      if (row.Facets == null || !schema[model]?.Facets) return row;
      if (!Array.isArray(row.Facets)) throw new TypeError("Expected Facets array");
      const root = model.split(".").pop(), key = root + "_Id";
      const known = byRoot[model] || {};
      row.Facets = row.Facets.filter(f => {
        if (!object(f)) throw new TypeError("Expected a facet");
        return f.IsDeleted == null || f.IsDeleted === 0 || f.IsDeleted === "0";
      }).map(f => {
        const name = f.EntityType;
        f.$facet = typeof name === "string" && own(known, name) ? name : null;
        if (f.$facet) decode(known[name], f);
        if (!own(f, key)) f[key] = own(f, "MAT_" + key) ? f["MAT_" + key] : row.Id;
        f.ParentId = f[key];
        Object.defineProperty(f, root, { value: row });
        return f;
      });
      return row;
    }

    function literal(type, value) {
      if (value === null) return "null";
      const json = scalar(type, value);
      if (type === "DateTimeOffset" || type === "Guid") return value;
      return typeof value === "string" && json.startsWith('"') ? "'" + value.replaceAll("'", "''") + "'" : json;
    }

    function query(client, app, path, model, state = {}) {
      function field(name) {
        let current = model, result;
        const parts = name.split("/");
        for (const key of parts) {
          if (key === "Facets" && parts.length > 1) throw new TypeError("Only root Facets are supported");
          const fields = schema[current];
          if (!fields || !own(fields, key)) throw new TypeError("Unknown field " + name);
          result = fields[key];
          if (result.apps && !result.apps.includes(app)) throw new TypeError("Unpublished field " + name);
          current = result.type;
        }
        return result;
      }
      const change = changes => query(client, app, path, model, { ...state, ...changes });
      const condition = text => change({ filter: state.filter ? "(" + state.filter + ") and (" + text + ")" : text });
      function columns(key, names) {
        if (!names.length) throw new TypeError("Select at least one field");
        const paths = new Set(state[key]?.split(","));
        for (const name of names) {
          if (!field(name).nav && key === "expand") throw new TypeError("Expected navigation field");
          paths.add(name);
        }
        return change({ [key]: [...paths].join(",") });
      }
      function order(name, desc, append) {
        const f = field(name);
        if (f.nav || f.type.endsWith("[]") || (append && !state.orderby)) throw new TypeError("Invalid order");
        return change({ orderby: (append ? state.orderby + "," : "") + name + (desc ? " desc" : "") });
      }
      function toUrl(absolute = false) {
        const { filter, orderby, skip, top, select, expand, count } = state;
        const args = options({ filter, orderby, skip: skip || undefined, top, select, expand, count });
        return absolute ? client.root + path + (args ? "?" + args : "") : args;
      }
      async function* pages(settings) {
        const start = new URL(toUrl(true)), seen = new Set();
        let url = start, left = state.top ?? Infinity;
        for (;;) {
          if (url.origin !== start.origin || url.pathname !== start.pathname || url.username || url.password ||
              url.hash || seen.has(url.href)) throw new TypeError("Unsafe or repeated continuation");
          seen.add(url.href);
          const page = await client.send(url.href, undefined, settings);
          page.value = page.value.slice(0, left).map(row => materialize(model, row));
          left -= page.value.length;
          const next = page["@odata.nextLink"];
          yield page;
          if (!left || !next) return;
          if (typeof next !== "string") throw new TypeError("Invalid continuation");
          url = new URL(next, url);
        }
      }
      async function collection(source) {
        let result;
        for await (const page of source) {
          if (!result) result = page;
          else for (const row of page.value) result.value.push(row);
          delete result["@odata.nextLink"];
        }
        return result;
      }
      const api = {
        toUrl, pages,
        whereRaw(expression) {
          if (typeof expression !== "string" || !expression.trim()) throw new TypeError("Expected an OData filter");
          return condition(expression.trim());
        },
        where(name, op, value) {
          const f = field(name);
          if (!["eq", "ne", "lt", "le", "gt", "ge"].includes(op) || f.nav || f.type.endsWith("[]"))
            throw new TypeError("Invalid comparison");
          return condition(name + " " + op + " " + literal(f.type, value));
        },
        contains(name, value) {
          if (field(name).type !== "String" || typeof value !== "string") throw new TypeError("Expected string");
          return condition("contains(" + name + "," + literal("String", value) + ")");
        },
        select: (...names) => columns("select", names),
        includes: (...names) => columns("expand", names),
        orderBy: name => order(name, false, false),
        orderByDescending: name => order(name, true, false),
        thenBy: name => order(name, false, true),
        thenByDescending: name => order(name, true, true),
        skip: n => change({ skip: size((state.skip ?? 0) + size(n)),
          top: state.top === undefined ? undefined : Math.max(0, state.top - n) }),
        take: n => change({ top: Math.min(state.top ?? Infinity, size(n)) }),
        includeCount: () => change({ count: true }),
        toListAsync: async settings => (await collection(pages(settings))).value,
        toPageAsync: async settings => (await pages(settings).next()).value,
        toPageListAsync: (index, length, settings) =>
          collection(api.skip((size(index, 1) - 1) * size(length, 1)).take(length).includeCount().pages(settings)),
        firstOrDefaultAsync: async settings => (await api.take(1).toListAsync(settings))[0] ?? null,
        anyAsync: async settings => (await change({ select: own(schema[model], "Id") ? "Id" : undefined, expand: undefined, count: undefined })
          .firstOrDefaultAsync(settings)) !== null,
        async countAsync(settings) {
          const page = await query(client, app, path, model, { filter: state.filter, top: 0, count: true }).toPageAsync(settings);
          const count = BigInt(numeric("Int64", page["@odata.count"]));
          if (count < 0n) throw new RangeError("Negative count");
          let n = count - BigInt(state.skip ?? 0);
          if (n < 0n) return 0;
          if (state.top !== undefined && n > BigInt(state.top)) return state.top;
          return n > BigInt(Number.MAX_SAFE_INTEGER) ? String(n) : Number(n);
        }
      };
      return api;
    }

    function bind(app, group) {
      const prefix = app + "/odata/";
      const target = client.apps[app] ??= { sets: {}, commands: {}, functions: {} };
      for (const [entry, [name, model]] of Object.entries(group.sets)) {
        target.sets[entry] = { queryable: () => query(getClient(), app, prefix + name, model) };
      }
      for (const [name, [input, output]] of Object.entries(group.commands)) {
        target.commands[name] = {
          async sendCommand(parameters, settings) {
            const body = '{"command":' + serialize(input, parameters) + "}";
            const c = getClient();
            return decode(output, await c.send(c.root + prefix + name, body, settings));
          }
        };
      }
      for (const [name, [input, output]] of Object.entries(group.functions)) {
        target.functions[name] = {
          async queryAsync(parameters, values = {}, settings) {
            const args = options(values);
            const c = getClient();
            const url = c.root + prefix + name + "(function=@x)?@x=" + encode(serialize(input, parameters));
            const page = await c.send(url + (args ? "&" + args : ""), undefined, settings);
            page.value = page.value.map(row => decode(output, row));
            return page;
          }
        };
      }
    }

    function registerApp(definition) {
      const { app, group, models } = compileApp(definition, apps);
      const merged = {};
      for (const kind of Object.keys(group))
        merged[kind] = { ...apps[app]?.[kind], ...group[kind] };
      Object.assign(schema, models);
      apps[app] = merged;
      bind(app, group);
      return client.apps[app];
    }

    for (const [app, group] of Object.entries(apps)) bind(app, group);
    for (const [name, [app, entry]] of Object.entries(defaults)) client[name] = client.apps[app].sets[entry];
    return client;
  }

  let shared;
  window.OpcenterSdk = Object.assign(endpoints(() => {
    if (!shared) throw new Error("Configure OpcenterSdk first");
    return shared;
  }), {
    RequestError,
    configure(config) { shared = connection(config); },
    createClient(config) {
      const c = connection(config);
      return endpoints(() => c);
    }
  });
})(/* CONTRACTS */);
