import { createServer } from "node:http";
import { once } from "node:events";
import { readFileSync } from "node:fs";
import { fileURLToPath } from "node:url";
import assert from "node:assert/strict";
import { chromium } from "playwright-core";

process.chdir(fileURLToPath(new URL(".", import.meta.url)));
const fixture = JSON.parse(readFileSync("../../tests/http.fixture", "utf8"));
const html = script => `<!doctype html><meta charset="utf-8">
<script src="/${script}"></script><script src="/checks.js"></script>`;
const files = {
  "/": html("opcenter.sdk.js"), "/min": html("opcenter.sdk.min.js"),
  "/opcenter.sdk.js": readFileSync("../dist/opcenter.sdk.js"),
  "/opcenter.sdk.min.js": readFileSync("../dist/opcenter.sdk.min.js"),
  "/checks.js": readFileSync("checks.js")
};
const requests = [];
function handler(req, res) {
  if (Object.hasOwn(files, req.url)) {
    res.setHeader("Content-Type", req.url.endsWith(".js") ? "text/javascript" : "text/html");
    return res.end(files[req.url]);
  }
  if (!req.url.startsWith("/sit-svc/")) { res.writeHead(404); return res.end(); }
  requests.push([req.method, req.url, req.headers.authorization]);
  if (!req.url.includes("/blocked/")) {
    res.setHeader("Access-Control-Allow-Origin", "*");
    res.setHeader("Access-Control-Allow-Headers", "authorization,content-type");
    res.setHeader("Access-Control-Allow-Methods", "GET,POST");
  }
  if (req.method === "OPTIONS") return res.end();
  res.setHeader("Content-Type", "application/json");
  res.end(JSON.stringify(fixture.rows));
}
const servers = [createServer(handler), createServer(handler)];
let browser;
try {
  for (const server of servers) {
    server.listen(0, "127.0.0.1");
    await once(server, "listening");
  }
  const [base, cross] = servers.map(s => "http://127.0.0.1:" + s.address().port);
  browser = await chromium.launch({ channel: process.env.BROWSER_CHANNEL || "chrome", headless: true });
  console.log("Chromium", browser.version());
  for (const path of ["/", "/min"]) {
    requests.length = 0;
    const page = await browser.newPage();
    page.on("pageerror", e => console.error(e.message));
    await page.goto(base + path);
    const total = await page.evaluate(input => window.check(input), { fixture, base, cross });
    assert.equal(requests.filter(([method]) => method === "OPTIONS").length, 2);
    assert.deepEqual(requests.filter(([m]) => m === "GET"), [
      ["GET", fixture.query, "Bearer same"], ["GET", fixture.query, "Bearer cross"]
    ]);
    console.log(path, total, "checks passed, same-origin and CORS verified");
    await page.close();
  }
} finally {
  await browser?.close();
  for (const server of servers) server.close();
}
