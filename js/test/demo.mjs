import assert from "node:assert/strict";
import { createServer } from "node:http";
import { once } from "node:events";
import { chromium } from "playwright-core";

// Load the deliverable itself and reject any dependency on neighboring files.
const demo = new URL("../dist/OpcenterSdkDemo.html", import.meta.url).href;
const browser = await chromium.launch({ channel: process.env.BROWSER_CHANNEL || "chrome", headless: true });
try {
  const page = await browser.newPage({ viewport: { width: 1366, height: 920 } });
  page.setDefaultTimeout(3500);
  const errors = [], traffic = [];
  page.on("pageerror", e => errors.push(e.message));
  page.on("console", e => { if (e.type() === "error") errors.push(e.text()); });
  page.on("request", r => { if (r.url() !== demo) traffic.push(r.url()); });
  await page.route(/^https?:/, route => route.abort());
  await page.goto(demo);
  const settled = async () => {
    await page.waitForFunction(() => !busy);
    assert.deepEqual(errors, []);
    assert(await page.locator("#failure").isHidden(), await page.locator("#failure").textContent());
  };
  const click = async selector => {
    await page.locator(selector).first().click();
    await settled();
  };
  const text = selector => page.locator(selector).first().innerText();
  const tab = name => click('[data-tab="' + name + '"]');
  const view = name => click('[data-view="' + name + '"]');
  await settled();
  assert.equal(await text("#authStatus"), "未配置");
  assert.equal(await page.locator("#mock, #live").count(), 0);
  assert.equal(traffic.length, 0);
  // Use real Fetch from file:// against a loopback-only OP stand-in.
  await page.unrouteAll();
  const server = createServer((req, res) => {
    res.setHeader("Access-Control-Allow-Origin", "*");
    res.setHeader("Access-Control-Allow-Methods", "GET, POST");
    res.setHeader("Access-Control-Allow-Headers", "authorization, content-type");
    if (req.method === "OPTIONS") {
      preflights++;
      return res.end();
    }
    const url = new URL(req.url, origin);
    res.setHeader("Content-Type", "application/json");
    const reply = data => res.end(JSON.stringify(data));
    if (req.method === "POST" && url.pathname === "/sit-auth/OAuth/Token") {
      let body = "";
      req.setEncoding("utf8");
      req.on("data", chunk => { body += chunk; });
      req.on("end", () => {
        const fields = new URLSearchParams(body);
        const expected = Buffer.from(username + ":" + password).toString("base64");
        logins.push(req.headers.authorization === "Basic " + expected && fields.size === 4 &&
          fields.get("username") === username && fields.get("password") === password &&
          fields.get("grant_type") === "password" && fields.get("scope") === "global");
        reply({ access_token: token, expires_in: 300 });
      });
      return;
    }
    if (req.method === "POST") {
      let body = "";
      req.setEncoding("utf8");
      req.on("data", chunk => { body += chunk; });
      req.on("end", () => {
        const data = JSON.parse(body);
        commands.push({ path: url.pathname, data, authenticated: req.headers.authorization === "Bearer " + token });
        if (data.command.Name === "Expired") { res.statusCode = 401; return reply({ error: { message: "expired" } }); }
        if (data.command.Name === "Denied") return reply({ Succeeded: false, Error: { ErrorMessage: "业务校验拒绝" } });
        reply({ Succeeded: true });
      });
      return;
    }
    requests.push({ method: req.method, url, authenticated: req.headers.authorization === "Bearer " + token });
    if (url.pathname.startsWith("/sit-svc/Denied/")) {
      res.statusCode = 401;
      return reply({ error: { message: "Invalid " + token } });
    }
    if (url.pathname.endsWith("GetConfigurationKeyList(function=@x)")) {
      return reply({ value: [
        { NId: "Display", Val: "示例配置", IsProtected: false },
        { NId: "Private", Val: "not-for-display", IsProtected: true }
      ] });
    }
    if (url.searchParams.get("$filter")?.includes("cancel")) return;
    const skip = Number(url.searchParams.get("$skip"));
    const expanded = url.searchParams.get("$expand") === "Facets";
    const value = Array.from({ length: 4 }, (_, n) => ({
      Id: String(skip + n), NId: "M-" + (skip + n), Name: "接口物料", Revision: "<b>01</b>",
      Facets: expanded ? [{
        EntityType: "Siemens.OpcenterEX.FN.MasterData.MaterialLabeling_MS.MSModel.DataModel.MaterialLabeling",
        DefaultLabelTemplate: "<img src=invalid>", SampleLabelTemplate: "REAL-DATA"
      }] : undefined
    }));
    reply({ "@odata.count": 5000000, value });
  });
  const token = "local-demo-fixture", requests = [], commands = [];
  const username = "DEMO\\测试", password = "mock,}///*&+%\"字", logins = [];
  let preflights = 0;
  server.listen(0, "127.0.0.1");
  await once(server, "listening");
  const origin = "http://127.0.0.1:" + server.address().port;
  try {
    assert(await page.locator('[data-tab="sets"]').isDisabled());
    await page.setViewportSize({ width: 390, height: 844 });
    assert(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth));
    await page.setViewportSize({ width: 1366, height: 920 });
    const configure = async plant => {
      const before = traffic.length;
      await page.fill("#server", origin);
      await page.fill("#plant", plant);
      await page.fill("#token", "Bearer " + token);
      await click("#connect");
      assert.equal(traffic.length, before);
      assert.equal(await text("#authStatus"), "Token 待验证");
      assert.equal(await text("#connect"), "认证");
      assert.equal(await page.locator("#apply").count(), 0);
      assert(!(await text("#source")).includes("Material"));
    };
    await configure("Line 1");
    assert.equal(requests.length, 0);
    assert.equal(await page.inputValue("#token"), "");
    // Exercise every generated form without invoking any selected service.
    const counts = await page.evaluate(() => {
      const totals = { sets: 0, functions: 0, commands: 0 };
      for (const kind of Object.keys(totals)) {
        openTab(kind);
        for (const app of [...$("#app").options].map(o => o.value)) {
          $("#app").value = app;
          fillList();
          for (const key of Object.keys(catalog.apps[app][kind])) {
            $("#endpoint").value = key;
            renderFields();
            const op = selected();
            if (kind === "sets") {
              const { query } = buildQuery(1);
              if (new URL(query.toUrl(true)).pathname !== op.path) throw Error(op.path);
            } else {
              const input = JSON.parse($("#arguments").value);
              if (!op.endpoint || op.fields.some(([k, f]) => f.required && !(k in input))) throw Error(op.path);
            }
            totals[kind]++;
          }
        }
      }
      return totals;
    });
    assert.deepEqual(counts, { sets: 495, functions: 116, commands: 1322 });
    console.log("Forms checked offline:", counts);
    assert.equal(commands.length, 0);
    await tab("sets");
    assert.equal(await page.inputValue("#endpoint"), "Materials");
    await click("#url");
    assert.equal(requests.length, 0);
    await click("#run");
    const first = requests[0].url;
    assert.equal(first.pathname, "/sit-svc/Line%201/Application/Material/odata/Material");
    assert.equal(first.searchParams.get("$expand"), "Facets");
    assert.equal(first.searchParams.get("$count"), "true");
    assert.equal(first.searchParams.get("$top"), "10");
    assert.match(await text("#detail"), /REAL-DATA/);
    assert.equal(await page.locator("#panel img, td b").count(), 0);
    await click('[data-page="2"]');
    assert.equal(requests.at(-1).url.searchParams.get("$skip"), "10");
    await click("#expand");
    await page.fill("#term", "O'Brien");
    await page.fill("#filter", "IsCurrent eq true");
    await page.fill("#select", "Id,Name");
    await page.fill("#order", "Name desc, Id");
    await click("#run");
    const args = requests.at(-1).url.searchParams;
    assert(!args.has("$expand"));
    assert.equal(args.get("$filter"), "(contains(Name,'O''Brien')) and (IsCurrent eq true)");
    assert.equal(args.get("$select"), "Id,Name");
    assert.equal(args.get("$orderby"), "Name desc,Id");
    await view("request");
    assert(!(await text("#source")).includes(token));
    await page.selectOption("#app", "PICore");
    await page.selectOption("#endpoint", "Materials");
    await click("#run");
    assert(requests.at(-1).url.pathname.endsWith("/PICore/odata/MAT_Material"));
    await page.selectOption("#app", "UDM");
    await page.fill("#search", "WorkOrders");
    await page.selectOption("#endpoint", "WorkOrders");
    await click("#run");
    assert(requests.at(-1).url.pathname.endsWith("/UDM/odata/WorkOrder"));
    await tab("functions");
    const domain = "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee";
    await page.fill("#arguments", JSON.stringify({ ConfigurationAppDomain_Id: domain }));
    await click("#read");
    assert.equal(JSON.parse(requests.at(-1).url.searchParams.get("@x")).ConfigurationAppDomain_Id, domain);
    assert.equal(requests.at(-1).url.searchParams.get("$top"), "10");
    assert.match(await text("#result"), /示例配置/);
    assert(!(await text("body")).includes("not-for-display"));
    await tab("commands");
    assert.equal(await page.inputValue("#endpoint"), "UpdateMaterial");
    await page.click("#preview");
    await page.waitForFunction(() => !busy);
    assert.match(await text("#failure"), /required field Id/);
    const command = { Id: domain, Name: "Test" };
    await page.fill("#arguments", JSON.stringify(command));
    await click("#preview");
    assert.match(await text("#confirmUrl"), /Line%201\/Application\/Material\/odata\/UpdateMaterial/);
    assert.deepEqual(JSON.parse(await text("#confirmBody")), { command });
    await click("#back");
    assert.equal(commands.length, 0);
    assert(await page.evaluate(async () => {
      try {
        await connection.client.apps.Material.commands.UpdateMaterial.sendCommand({ Id: "aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee" });
        return false;
      } catch (error) { return error instanceof OpcenterSdk.RequestError; }
    }));
    await click("#preview");
    await page.evaluate(() => { document.querySelector("#send").click(); document.querySelector("#send").click(); });
    await settled();
    assert.equal(commands.length, 1);
    assert.deepEqual(commands[0], { path: "/sit-svc/Line%201/Application/Material/odata/UpdateMaterial", data: { command }, authenticated: true });
    assert.match(await text("#result"), /成功/);
    await view("request");
    assert.match(await text("#source"), /"command"/);
    assert(!(await text("#source")).includes(token));
    await page.fill("#arguments", JSON.stringify({ ...command, Name: "Denied" }));
    await click("#preview");
    await click("#send");
    assert.match(await text("#result"), /业务校验拒绝/);
    await page.fill("#arguments", JSON.stringify({ ...command, Name: "Expired" }));
    await click("#preview");
    await page.click("#send");
    await page.waitForFunction(() => !busy);
    assert.equal(commands.length, 3);
    assert.match(await text("#failure"), /401/);
    assert(errors.every(e => /401/.test(e)));
    errors.length = 0;
    await page.fill("#search", "CreateMaterial");
    await page.selectOption("#endpoint", "CreateMaterial");
    await page.fill("#arguments", JSON.stringify({ NId: "Example", Revision: "01" }));
    await click("#preview");
    assert.match(await text("#confirmUrl"), /CreateMaterial/);
    await page.keyboard.press("Escape");
    assert.equal(commands.length, 3);
    await click("#settings");
    await configure("");
    await tab("sets");
    await click("#run");
    assert.equal(requests.at(-1).url.pathname, "/sit-svc/Application/Material/odata/Material");
    assert(preflights > 0);
    await page.fill("#term", "cancel");
    await page.click("#run");
    await page.click("#cancel");
    await page.waitForFunction(() => !busy);
    assert.match(await text("#failure"), /取消/);
    await click("#settings");
    await configure("Denied");
    await tab("sets");
    await page.click("#run");
    await page.waitForFunction(() => !busy);
    assert.match(await text("#failure"), /401/);
    assert(!(await text("body")).includes(token));
    assert(requests.every(r => r.method === "GET" && r.authenticated));
    assert(traffic.every(url => new URL(url).origin === origin));
    assert(errors.every(e => /401/.test(e)), errors.join("\n"));
    errors.length = 0;
    await click("#disconnect");
    assert.equal(await text("#count"), "0 条");
    assert.equal(await page.inputValue("#token"), "");
    const importFile = async contents => {
      const chooser = page.waitForEvent("filechooser");
      await page.click("#importSettings");
      await (await chooser).setFiles({ name: "appsettings.json", mimeType: "application/json", buffer: Buffer.from(contents) });
      await page.waitForFunction(() => !busy);
    };
    const config = { BaseURL: origin, PlantId: "Demo Plant", UserNId: username, Password: password };
    const prior = requests.length;
    await importFile('{"OPCenterAPI": "private-notice"');
    assert.match(await text("#failure"), /无法解析/);
    assert(!(await text("body")).includes("private-notice"));
    await importFile('\uFEFF{ // synthetic settings\n"OPCenterAPI":' + JSON.stringify(config) +
      ', /* ignored */ "DBConnectConfigs": ["db-only"],}');
    assert.equal(await page.inputValue("#server"), origin);
    assert.equal(await page.inputValue("#plant"), config.PlantId);
    assert(!(await page.locator("#server").isEditable()));
    assert(await page.locator("#token").isHidden());
    await page.click("#connect");
    await page.waitForFunction(() => !busy);
    assert.match(await text("#failure"), /勾选/);
    assert.equal(requests.length, prior);
    assert.equal(logins.length, 0);
    await page.check("#allowHttp");
    await click("#connect");
    assert.deepEqual(logins, [true]);
    assert.equal(requests.length, prior);
    assert.equal(await text("#authStatus"), "认证成功");
    assert.equal(await text("#count"), "0 条");
    await tab("sets");
    await click("#run");
    assert.equal(requests.at(-1).url.pathname, "/sit-svc/Demo%20Plant/Application/Material/odata/Material");
    assert.equal(await text("#authStatus"), "读取成功");
    await view("request");
    for (const secret of [username, password, "db-only", token]) assert(!(await text("body")).includes(secret));
    assert.equal(requests.length, prior + 1);
    await click("#settings");
    await importFile(JSON.stringify({ OPCenterAPI: { ...config, Token: "Bearer " + token } }));
    await click("#connect");
    assert.equal(requests.length, prior + 1);
    assert.equal(await text("#authStatus"), "Token 待验证");
    await tab("sets");
    await click("#run");
    assert.equal(logins.length, 1);
    assert(requests.every(r => r.method === "GET" && r.authenticated));
    assert(traffic.every(url => new URL(url).origin === origin));
    await click("#disconnect");
    assert.equal(await text("#authStatus"), "未配置");
    assert.equal(commands.length, 3);
    await configure("Lab");
    const beforeExtension = traffic.length;
    await tab("extensions");
    await click("#example");
    const def = JSON.parse(await page.inputValue("#definition"));
    assert.equal(def.app, "Site");
    await page.fill("#definition", '{"app":"../bad","commands":{"Action":{}}}');
    await page.click("#register");
    await page.waitForFunction(() => !busy);
    assert.match(await text("#failure"), /identifier/);
    const chooser = page.waitForEvent("filechooser");
    await page.click("#importDefinition");
    await (await chooser).setFiles({ name: "site.json", mimeType: "application/json", buffer: Buffer.from(JSON.stringify(def)) });
    await page.waitForFunction(() => !busy);
    await click("#register");
    assert.match(await text("#source"), /client\.registerApp/);
    assert.equal(await page.locator("#registered button").count(), 3);
    await click('[data-key="Items"]');
    assert.equal(await page.inputValue("#app"), "Site");
    await click("#url");
    assert.equal(traffic.length, beforeExtension);
    await click("#run");
    const sitePath = "/sit-svc/Lab/Application/Site/odata/";
    assert.equal(requests.at(-1).url.pathname, sitePath + "SiteItem");
    await tab("extensions");
    await click('[data-key="FindItem"]');
    assert.deepEqual(JSON.parse(await page.inputValue("#arguments")), { NId: null });
    await page.fill("#arguments", '{"NId":"A1"}');
    await click("#read");
    assert.equal(requests.at(-1).url.pathname, sitePath + "FindItem(function=@x)");
    assert.equal(JSON.parse(requests.at(-1).url.searchParams.get("@x")).NId, "A1");
    await tab("extensions");
    await click('[data-key="RegisterItem"]');
    await page.fill("#arguments", '{"NId":"A1"}');
    await click("#preview");
    assert.equal(commands.length, 3);
    assert.equal(await text("#confirmUrl"), "POST " + origin + sitePath + "RegisterItem");
    await click("#send");
    assert.equal(commands.length, 4);
    assert.deepEqual(commands.at(-1), { path: sitePath + "RegisterItem", data: { command: { NId: "A1" } }, authenticated: true });
    await click("#disconnect");
    await configure("Lab");
    await tab("sets");
    assert.equal(await page.locator('#app option[value="Site"]').count(), 0);
    assert(traffic.every(url => new URL(url).origin === origin));
    await click("#disconnect");
    assert.deepEqual(errors, []);
    console.log("GET:", requests.length, "OPTIONS:", preflights, "OAuth:", logins.length, "Command:", commands.length);
  } finally {
    server.closeAllConnections();
    server.close();
  }
} finally {
  await browser.close();
}
