import { readFileSync, writeFileSync, mkdirSync } from "node:fs";
import { createHash } from "node:crypto";
import { execFileSync } from "node:child_process";
import { fileURLToPath } from "node:url";
import assert from "node:assert/strict";
import { minify } from "terser";

process.chdir(fileURLToPath(new URL(".", import.meta.url)));
const read = name => readFileSync(name, "utf8").replaceAll("\r\n", "\n");
mkdirSync("obj", { recursive: true });
execFileSync("dotnet", ["../tools/Contracts/bin/Release/net6.0/Contracts.dll",
  "../bin/Release/net6.0/Opcenter.Sdk.dll", "obj/contracts.json"], { stdio: "inherit" });
const source = read("obj/contracts.json");
const { sets, actions, models, facets } = JSON.parse(source);
const inventory = read("../tests/Opcenter.Sdk.Tests/OP2307.EntitySets.txt").trim().split("\n")
  .filter(line => !line.startsWith("#")).map(line => line.split("|").map(x => x.trim()).join("|"));
assert.deepEqual(sets.map(s => "Opcenter.Sdk." + s.model + "|" + s.owner + "." + s.entry + "|" + s.app + "/" + s.name).sort(), inventory.sort());
// Pinned from 49ecbb2. Review the full obj/contracts.json diff before accepting a new baseline.
assert.equal(createHash("sha256").update(source).digest("hex"),
  "9de255dae737385a8a2ae855d41ab997651989f71665aa4ea1f8f0a7d3714358", "OP2307 contract drift");

const quote = JSON.stringify;
const apps = Object.create(null);
const defaults = Object.create(null);
const app = name => apps[name] ??= { sets: {}, commands: {}, functions: {} };
function add(group, key, value) {
  assert.match(key, /^[A-Za-z_]\w*$/);
  assert(!(key in group) && !["__proto__", "constructor", "prototype"].includes(key), key);
  group[key] = value;
}
for (const s of sets) {
  add(app(s.app).sets, s.entry, [s.name, s.model]);
  if (s.primary) add(defaults, s.model.split(".").pop(), [s.app, s.entry]);
}
for (const key of ["apps", "configure", "createClient", "registerApp", "RequestError"]) assert(!(key in defaults), key);
for (const a of actions) add(app(a.app)[a.kind], a.name, [a.request, a.response]);

const scalar = {
  String: "string", Guid: "string", DateTimeOffset: "string", Base64: "string", TimeSpan: "string",
  Int16: "number", Int32: "number", Boolean: "boolean", JsonElement: "unknown",
  Int64: "number | string", Decimal: "string"
};
const ref = id => "Models[" + quote(id) + "]";
function typeOf(type, input) {
  if (type.endsWith("[]")) return "Array<" + typeOf(type.slice(0, -2), input) + ">";
  if (input && type === "Int64") return "number | string | bigint";
  if (type in scalar) return scalar[type];
  assert(Object.hasOwn(models, type), type);
  return ref(type);
}

const output = [read("api.d.ts").trimEnd(), "  interface Models {"];
const schema = {};
const byRoot = {};
for (const { root, entityType, model } of facets) (byRoot[root] ??= {})[entityType] = model;
const inputs = new Set(actions.map(a => a.request));
for (const [id, m] of Object.entries(models)) {
  if (m.values) {
    const values = Object.keys(m.values);
    schema[id] = values;
    output.push("    " + quote(id) + ": " + values.map(quote).join(" | ") + ";");
    continue;
  }
  const fields = schema[id] = {};
  output.push("    " + quote(id) + ": {");
  for (const [name, f] of Object.entries(m.fields)) {
    const { type, required, nullable, apps, nav } = f;
    assert.match(f.clr, /^[A-Za-z_]\w*$/);
    assert(!["__proto__", "prototype", "constructor"].includes(name) && name.length > 0);
    fields[name] = { type, required: required || undefined, apps: apps ?? undefined, nav: nav || undefined };
    let ts = typeOf(type, inputs.has(id));
    if (name === "Facets" && byRoot[id]) {
      const known = Object.entries(byRoot[id]).map(([key, model]) =>
        "(" + ref(model) + " & { $facet: " + quote(key) + " })");
      ts = "Array<" + [...known, "(" + ref(type.slice(0, -2)) + " & { $facet: null })"].join(" | ") + ">";
    }
    const mandatory = required || (name === "Succeeded" && type === "Boolean");
    output.push("      " + quote(name) + (mandatory ? "" : "?") + ": " + ts + (nullable && !mandatory ? " | null" : "") + ";");
  }
  output.push("    };");
}
output.push("  }", "  interface Apps {");
for (const [name, groups] of Object.entries(apps)) {
  output.push("    readonly " + quote(name) + ": {");
  for (const [kind, entries] of Object.entries(groups)) {
    output.push("      readonly " + kind + ": {");
    for (const [key, [first, second]] of Object.entries(entries)) {
      const type = kind === "sets" ? "EntitySet<" + ref(second) + ">" :
        (kind === "commands" ? "Command" : "ReadingFunction") + "<" + ref(first) + ", " + ref(second) + ">";
      output.push("        readonly " + quote(key) + ": " + type + ";");
    }
    output.push("      };");
  }
  output.push("    };");
}
output.push("  }", "  const apps: Apps;");
for (const [name, [appName, entry]] of Object.entries(defaults))
  output.push("  const " + name + ": Apps[" + quote(appName) + ']["sets"][' + quote(entry) + "];");
output.push("  interface Client {", "    readonly apps: Apps;");
for (const name of Object.keys(defaults)) output.push("    readonly " + name + ": typeof OpcenterSdk." + name + ";");
output.push("  }", "}", "");

const runtime = read("runtime.js").replace("/* CONTRACTS */", () => quote({ apps, defaults, schema, byRoot }));
const min = await minify(runtime, { ecma: 2020 });
mkdirSync("dist", { recursive: true });
writeFileSync("dist/opcenter.sdk.js", runtime);
writeFileSync("dist/opcenter.sdk.min.js", min.code + "\n");
writeFileSync("dist/opcenter.sdk.d.ts", output.join("\n"));
await import("./demo/build.mjs");
