import { readFileSync, writeFileSync } from "node:fs";

const file = name => new URL(name, import.meta.url);
const read = name => readFileSync(file(name), "utf8").replaceAll("\r\n", "\n");
// Reuse the SDK's schemas and wire serializer privately in the single-file tool.
const sdk = read("../dist/opcenter.sdk.js");
if (!sdk.includes("/* DEMO_BINDINGS */")) throw new Error("Rebuild the browser SDK before building the tool.");
const html = read("template.html")
  .replace("/* SDK */", () => sdk.replace("/* DEMO_BINDINGS */", "catalogs.set(client, { apps, schema, parse, serialize, serviceRoot });")
    .replace(/<\/script/gi, "<\\/script"))
  .replace("/* DEMO */", () => read("demo.js").replace("/* SITE_EXAMPLE */ null", () =>
    JSON.stringify(JSON.parse(read("site.example.json"))).replaceAll("<", "\\u003c")));
writeFileSync(file("../dist/OpcenterSdkDemo.html"), html);
