const $ = selector => document.querySelector(selector);
const $$ = selector => [...document.querySelectorAll(selector)];
const paths = {
  cube: "m12 2 9 5v10l-9 5-9-5V7z M3 7l9 5 9-5 M12 12v10 M7.5 4.5l9 5",
  send: "M3 3l19 9-19 9 3-9z M6 12h16",
  key: "M14 14a6 6 0 1 0-4-4l-8 8v4h4v-3h3v-2l3-3z M17 7h.01",
  book: "M3 5a12 12 0 0 1 9 1 12 12 0 0 1 9-1v15a12 12 0 0 0-9 1 12 12 0 0 0-9-1z M12 6v15",
  reset: "M3 11a9 9 0 1 1 2 7 M3 4v7h7",
  search: "M17 10a7 7 0 1 1-14 0 7 7 0 0 1 14 0 M15 15l6 6",
  copy: "M8 8h13v13H8z M4 15H3V3h12v1",
  layers: "m12 3 10 5-10 5L2 8z M2 12l10 5 10-5 M2 16l10 5 10-5",
  left: "m15 6-6 6 6 6", right: "m9 6 6 6-6 6"
};
const icon = key => '<svg aria-hidden="true" viewBox="0 0 24 24"><path d="' + paths[key] + '"/></svg>';
$$("[data-icon]").forEach(el => el.outerHTML = icon(el.dataset.icon));
const escapeHtml = text => String(text).replaceAll("&", "&amp;").replaceAll("<", "&lt;").replaceAll(">", "&gt;").replaceAll('"', "&quot;");
const json = value => JSON.stringify(value, null, 2);
const records = [];
let connection = null, current = null, controller, busy = false;
let tab, requestId, activeCode, pageResult, operation, pending;
const sensitive = /password|secret|authorization|token|api[_-]?key|cookie|credential|privatekey|signature|certificate|passphrase/i;

function sanitized(value, token) {
  if (typeof value === "string") return value.replaceAll(token, "***");
  if (Array.isArray(value)) return value.map(item => sanitized(item, token));
  if (!value || typeof value !== "object") return value;
  const protect = value.IsProtected === true || ("Val" in value && value.IsProtected !== false) ||
    sensitive.test(value.NId) || sensitive.test(value.Name);
  return Object.fromEntries(Object.entries(value).map(([key, field]) => [
    key,
    sensitive.test(key) || (/^(val|value)$/i.test(key) && protect && !Array.isArray(field)) ||
      key === "@odata.nextLink" ? "***" : sanitized(field, token)
  ]));
}

// Each call is scoped to a selected catalog entry. Only a confirmed POST can
// consume the single-use write permission, including when the transport fails.
async function dispatchFetch(address, options) {
  const url = new URL(address), session = connection, op = operation;
  const post = options.method === "POST";
  if (!op || !session || session !== op.session || url.origin !== session.origin ||
      url.pathname !== op.path || url.username || url.password || url.hash ||
      (post ? !op.confirmed || url.search || options.body !== op.body :
        options.method !== "GET" || op.body !== undefined || options.body !== undefined))
    throw new Error("请求与已选择的接口不一致。");
  if (post) op.confirmed = false;
  showProgress(post ? "正在提交命令，请勿重复操作…" : "正在读取 OP 数据…");
  const name = op.app + "/" + op.name;
  const visible = new URL(address);
  for (const key of [...visible.searchParams.keys()]) {
    if (sensitive.test(key)) visible.searchParams.set(key, "***");
    if (key === "@x") visible.searchParams.set(key, JSON.stringify(op.display));
  }
  const method = options.method;
  const request = method + " " + session.forDisplay(visible.href) + "\nAuthorization: Bearer ***\nAccept: application/json" +
    (post ? "\nContent-Type: application/json\n\n" + json(op.display) : "");
  const entry = { method, name, requestId, request, status: "未完成" };
  try {
    const response = await window.fetch(url, {
      method, headers: options.headers, body: options.body, signal: options.signal, credentials: "omit",
      cache: "no-store", redirect: "error", referrerPolicy: "no-referrer"
    });
    entry.status = response.status;
    if (response.status === 401) session.status = "令牌失效";
    const body = await response.text();
    try { entry.result = session.forDisplay(catalog.parse(body)) ?? {}; }
    catch { entry.result = { message: "服务器未返回 JSON，请检查地址与认证方式。" }; }
    return new Response(body || null, { status: response.status });
  } finally {
    entry.result ??= { message: "未收到完整响应" };
    if (session === connection) record(entry);
  }
}

let imported = null;

// Match the .NET test loader's UTF-8, comments and trailing commas. Keep quoted URLs
// and escaped characters intact. Never propagate parser excerpts containing secrets.
function parseSettings(text) {
  let api;
  try {
    const cleaned = text.replace(/^\uFEFF/, "").replace(/"(?:[^"\\]|\\.)*"|\/\/[^\r\n]*|\/\*[\s\S]*?\*\//g,
      part => part.startsWith('"') ? part : " ");
    api = JSON.parse(cleaned.replace(/"(?:[^"\\]|\\.)*"|,\s*(?=[}\]])/g,
      part => part.startsWith('"') ? part : "")).OPCenterAPI;
  } catch {
    throw new Error("无法解析配置，请选择 UTF-8 格式的 appsettings.json。");
  }
  if (typeof api?.BaseURL !== "string") throw new Error("缺少 OPCenterAPI.BaseURL，请检查配置文件。");
  const origin = serverOrigin(api.BaseURL.trim());
  const plant = typeof api.PlantId === "string" ? api.PlantId.trim() : "";
  const token = [api.Token, api.AccessToken, api.access_token].find(v => typeof v === "string" && v.trim());
  if (token) return { origin, plant, token: normalizeToken(token) };
  if (typeof api.UserNId === "string" && api.UserNId.trim() && typeof api.Password === "string" && api.Password)
    return { origin, plant, username: api.UserNId, password: api.Password };
  return { origin, plant };
}

async function importSettings(input) {
  const file = input.files[0];
  input.value = "";
  if (!file) return;
  clearSession();
  connectionPanel();
  inspect(null);
  updateStatus();
  let text;
  try { text = await file.text(); }
  catch { throw new Error("无法读取所选文件，请重新选择。"); }
  controller.signal.throwIfAborted();
  imported = parseSettings(text);
  $("#server").value = imported.origin;
  $("#server").readOnly = true;
  $("#plant").value = imported.plant;
  $("#manual").hidden = false;
  $("#tokenField").hidden = !!(imported.token || imported.username);
  $("#httpWarning").hidden = !imported.origin.startsWith("http:");
  $("#httpConsent").hidden = !imported.username;
  if (imported.username) {
    $("#importInfo").textContent = "已读取 OPCenterAPI 账号配置。核对下方地址后，点击认证才会将账号和密码发送到该服务器的 /sit-auth/OAuth/Token。";
  } else {
    $("#importInfo").textContent = imported.token ? "已读取 OPCenterAPI 地址和 Token。应用前请核对下方地址。" :
      "已读取 OPCenterAPI 地址，配置中没有可用的 Token 或完整账号，请手动填写 Token。";
  }
  connectionExample(imported.origin, imported.plant);
  inspect(null);
}

function normalizeToken(value) {
  const token = value.trim().replace(/^Bearer\s+/i, "");
  if (!token || /^Bearer$/i.test(token) || /[^\x21-\x7e]/.test(token)) throw new Error("请输入有效的 Bearer Token。");
  return token;
}

function showProgress(text) {
  $("#progressText").textContent = text;
  $("#progress").hidden = false;
  panel.inert = true;
  panel.setAttribute("aria-busy", "true");
}

// Use the .NET provider's default Basic
// scheme, no redirects, no automatic retry and no credential or response logging.
async function requestAccessToken({ origin, username, password }) {
  showProgress("正在向 OP 认证服务获取 Token…");
  const timer = setTimeout(() => controller.abort(), 30000);
  try {
    const bytes = new TextEncoder().encode(username + ":" + password);
    const basic = btoa(Array.from(bytes, byte => String.fromCharCode(byte)).join(""));
    const response = await window.fetch(origin + "/sit-auth/OAuth/Token", {
      method: "POST", credentials: "omit", cache: "no-store", redirect: "error",
      referrerPolicy: "no-referrer", signal: controller.signal,
      headers: { Authorization: "Basic " + basic, Accept: "application/json" },
      body: new URLSearchParams({ grant_type: "password", scope: "global", username, password })
    });
    if (!response.ok) throw new Error("HTTP " + response.status);
    const payload = await response.json();
    return normalizeToken(payload.access_token);
  } catch (error) {
    const reason = controller.signal.aborted ? "请求已取消或超时" :
      /^HTTP \d{3}$/.test(error.message) ? error.message : "请检查认证方式、网络、证书和 CORS";
    throw new Error("OP 认证失败（" + reason + "）。可重新导入配置，或手动填写 Token。");
  } finally {
    clearTimeout(timer);
  }
}

function clearSession() {
  imported = null;
  connection = null;
  catalog = null;
  pageResult = current = null;
  records.length = 0;
  operation = null;
  dismiss();
  $("#history").textContent = "";
  $("#source").textContent = "";
  if ($("#token")) $("#token").value = "";
  $("#failure").textContent = "";
}

function connectionExample(origin, plant) {
  activeCode = [
    "const client = OpcenterSdk.createClient({",
    "  baseUrl: " + JSON.stringify(origin || "https://op.example.com") + ",",
    "  plantId: " + JSON.stringify(plant || "") + ",",
    "  accessToken: token // 由当前页面提供",
    "});"
  ].join("\n");
}

function connectionPanel() {
  imported = null;
  connectionExample(connection?.origin, connection?.plant);
  panel.innerHTML = title("Bearer", "OP 连接设置", "OP2307") +
    '<div class="stack"><div class="import-box"><div class="actions">' +
    '<button class="btn" id="importSettings">' + icon("book") + '导入 appsettings.json</button>' +
    '<input id="configFile" type="file" accept=".json,application/json" hidden>' +
    '<button id="manual" class="link" hidden>清除导入，手动填写</button></div>' +
    '<p class="note" id="importInfo" role="status">可选择 SDK 根目录的本地文件。仅使用 OPCenterAPI 配置，选择文件不会上传或发起登录。</p></div>' +
    '<label class="label">OP 服务器地址<input id="server" autocomplete="off" spellcheck="false" placeholder="https://op.example.com:443"></label>' +
    '<label class="label">PlantId（可选）<input id="plant" autocomplete="off" placeholder="留空使用默认 Application 路由"></label>' +
    '<label class="label" id="tokenField">Token<input type="password" id="token" autocomplete="off" spellcheck="false" placeholder="粘贴 Token，可包含 Bearer 前缀"></label>' +
    '<div class="notice warn" id="httpWarning" hidden>HTTP 会明文传输凭据，请优先使用 HTTPS。' +
    '<label id="httpConsent" hidden><input type="checkbox" id="allowHttp"> 我已核对目标地址，允许此次通过 HTTP 认证</label></div>' +
    '<div class="actions"><button class="btn primary" id="connect">认证</button>' +
    '<span class="hint">使用已有 Token 时，首次调用接口才会验证有效性。</span></div>' +
    '<p class="note">填写可信的服务根地址，无需附加 /sit-svc。凭据仅在页面内存中使用，断开或刷新即清除。若浏览器拦截跨域请求，可在可信的 OP 同源站点托管本页。</p></div>';
  $("#server").value = connection?.origin || "";
  $("#plant").value = connection?.plant || "";
  if (connection) $("#token").placeholder = "更改连接时请重新输入 Token";
  $("#httpWarning").hidden = !connection?.origin.startsWith("http:");
}

function serverOrigin(address) {
  if (!/^(?:https?:\/\/)?[^/?#@\\\s]+\/?$/i.test(address)) throw new Error("请填写 OP 主机名或 HTTP(S) 根地址，不能包含路径、凭据或查询参数。");
  let origin;
  try { origin = new URL(address.includes("://") ? address : "https://" + address).origin; }
  catch { throw new Error("无法解析服务器地址，请检查主机名和端口。"); }
  return origin;
}

async function applyConnection() {
  const origin = serverOrigin($("#server").value.trim()), plant = $("#plant").value.trim();
  if (imported && imported.origin !== origin) throw new Error("地址已变更，请重新导入配置。");
  if (/[/\\]/.test(plant) || plant === "." || plant === "..") throw new Error("PlantId 必须是单个路径段。");
  let token;
  const login = !!imported?.username;
  if (login) {
    if (origin.startsWith("http:") && !$("#allowHttp").checked)
      throw new Error("请使用 HTTPS，或核对服务器后勾选允许此次 HTTP 认证。");
    try { token = await requestAccessToken(imported); }
    finally {
      imported = null;
      connectionPanel();
      $("#server").value = origin;
      $("#plant").value = plant;
      $("#httpWarning").hidden = !origin.startsWith("http:");
    }
  } else token = imported?.token || normalizeToken($("#token").value);
  const client = OpcenterSdk.createClient({ baseUrl: origin, plantId: plant, accessToken: token,
    onSending: e => { requestId = e.requestId; } });
  clearSession();
  catalog = catalogs.get(client);
  const root = new URL(catalog.serviceRoot(origin, plant)).pathname;
  connection = { client, origin, plant, root, extensions: [], status: login ? "认证成功" : "Token 待验证",
    forDisplay: data => sanitized(data, token) };
  openTab("auth");
  $("#importInfo").textContent = (login ? "认证成功。" : "已载入 Token，尚未向服务器验证。") +
    "请选择通用查询、Reading Function 或 Command。";
}

function updateStatus() {
  const auth = $("#authStatus");
  auth.textContent = connection?.status ?? "未配置";
  auth.classList.toggle("expired", !connection || ["令牌失效", "调用失败"].includes(connection.status));
  $("#connection").hidden = !connection;
  $("#destination").textContent = connection ? connection.origin + "  ·  PlantId " + (connection.plant || "默认") : "";
  for (const button of $$("[data-tab]")) button.disabled = !connection && button.dataset.tab !== "auth";
}

function record(event) {
  current = { ...event, time: new Date().toTimeString().slice(0, 8), code: activeCode };
  records.unshift(current);
  if (records.length > 60) records.pop();
}

function showCode(text) {
  if (text.length > 80000) {
    $("#source").textContent = text;
    return;
  }
  const tokens = /"(?:[^"\\]|\\.)*"|\/\/[^\n]*|\b(?:const|let|async|await|return|true|false|null)\b|\b\d+\b|\b\w+(?=\()/g;
  const source = $("#source");
  source.textContent = "";
  let offset = 0;
  for (const token of text.matchAll(tokens)) {
    source.append(text.slice(offset, token.index));
    const span = document.createElement("span"), t = token[0];
    span.className = t.startsWith("//") ? "cm" : t[0] === '"' ? "val" : /^\d/.test(t) ? "num" :
      text[token.index + t.length] === "(" ? "fn" : "kw";
    span.textContent = t;
    source.append(span);
    offset = token.index + t.length;
  }
  source.append(text.slice(offset));
  source.scrollTop = 0;
}

function inspect(entry, view = "code") {
  current = entry;
  const preview = !entry;
  $$("[data-view]").forEach(button => {
    button.disabled = preview && button.dataset.view !== "code";
    button.setAttribute("aria-pressed", button.dataset.view === view);
  });
  const content = preview ? activeCode : view === "code" ? entry.code : view === "request" ? entry.request : json(entry.result);
  showCode(content);
  $("#route").textContent = preview ? "JavaScript" : entry.method + "  " + entry.name;
  $("#route").title = preview ? "" : "SDK 请求编号 " + entry.requestId;
  $("#status").textContent = preview ? "待调用" :
    entry.status === 200 ? (entry.result.Succeeded === false ? "200 · 业务拒绝" : "200 OK") : String(entry.status);
  $("#status").className = !preview && (entry.status >= 400 || entry.result.Succeeded === false) ? "bad" : "";
  $("#count").textContent = records.length + " 条";
  $("#history").innerHTML = records.map((r, index) =>
    '<button class="entry" data-record="' + index + '" aria-pressed="' + (r === current) + '">' +
    '<time>' + r.time + '</time><i data-method="' + r.method + '">' + r.method + '</i><span class="grow">' +
    escapeHtml(r.name) + '</span><b class="' + (r.status >= 400 || r.result.Succeeded === false ? "err" : "") + '">' +
    (r.result.Succeeded === false ? "200 · 拒绝" : r.status) + '</b>' + icon("right") + '</button>').join("");
  if (current === records[0]) $("#history").scrollTop = 0;
}

const panel = $("#panel");
function title(method, name, note = "") {
  return '<div class="between title"><div class="row"><h2>' + name + '</h2><span class="verb ' +
    (method === "POST" ? "post" : "") + '">' + method + '</span></div><span class="hint">' + note + '</span></div>';
}
function info(label, value) {
  return '<div class="between info"><span>' + escapeHtml(label) + '</span><code>' + escapeHtml(value) + '</code></div>';
}

const kinds = {
  sets: ["通用查询", "实体集", "Material", "Materials"],
  functions: ["Reading Function", "读取函数", "Configuration", "GetConfigurationKeyList"],
  commands: ["Command", "命令", "Material", "UpdateMaterial"]
};
const own = (obj, key) => Object.prototype.hasOwnProperty.call(obj, key);
const option = (value, label = value) => '<option value="' + escapeHtml(value) + '">' + escapeHtml(label) + '</option>';
const selectedApp = () => catalog.apps[$("#app").value][tab];

function openTab(name, selectedAppName, selectedEntry) {
  if (!connection && name !== "auth") throw new Error("请先配置 OP 连接。");
  imported = pageResult = null;
  tab = name;
  $$("[data-tab]").forEach(el => el.setAttribute("aria-pressed", el.dataset.tab === name));
  if (name === "auth") { connectionPanel(); inspect(null); return; }
  if (name === "extensions") return extensionPanel();
  const [label, kind, initialApp, initialEntry] = kinds[name];
  const apps = Object.keys(catalog.apps).filter(app => Object.keys(catalog.apps[app][name]).length).sort();
  const count = apps.reduce((n, app) => n + Object.keys(catalog.apps[app][name]).length, 0);
  panel.innerHTML = title(name === "commands" ? "POST" : "GET", label, count.toLocaleString("en-US") + " 个入口") +
    '<div class="stack"><div class="pair"><label class="label">App<select id="app">' + apps.map(x => option(x)).join("") +
    '</select></label><label class="label">筛选当前 App<input type="search" id="search" placeholder="输入' + kind +
    '名称" autocomplete="off"></label></div><label class="label">' + kind + '<select id="endpoint"></select></label>' +
    '<div class="stack" id="fields"></div><div id="result" role="status"></div></div>';
  $("#app").value = selectedAppName ?? initialApp;
  fillList(selectedEntry ?? initialEntry);
}

const exampleDefinition = /* SITE_EXAMPLE */ null;
const registrationCode = def => "client.registerApp(" + json(def) + ");";

function extensionPanel() {
  panel.innerHTML = title("JS", "接口扩展", "仅当前连接") +
    '<div class="stack"><p class="note">粘贴或导入一个 App 的 JSON 定义。注册仅更新本地接口列表，不会发送请求。重新认证、断开或刷新后需重新注册。</p>' +
    '<div id="registered" class="stack" role="status"></div>' +
    '<div class="actions"><button class="btn" id="importDefinition">' + icon("book") + '导入 JSON</button>' +
    '<input id="definitionFile" type="file" accept=".json,application/json" hidden>' +
    '<button class="btn" id="example">填入示例</button></div>' +
    '<label class="label">接口定义<textarea id="definition" spellcheck="false" autocomplete="off" placeholder="填写 app 和 sets、functions、commands 中的至少一项"></textarea></label>' +
    '<p class="note">示例 Site 为虚构接口，请按 OP 发布的名称和参数修改。请勿填写账号、口令或 Token。</p>' +
    '<details><summary>字段与参数写法</summary><p class="note">支持 String、Guid、Boolean、Int16、Int32、Int64、Decimal、DateTimeOffset、TimeSpan、Base64 和 JsonElement。</p>' +
    '<p class="note">type 指定标量类型，嵌套对象使用 fields。required 表示必填输入，many 表示数组，nav 表示可展开导航。三个开关默认均为 false。</p></details>' +
    '<div><button class="btn primary" id="register">注册接口</button></div></div>';
  const list = connection.extensions;
  activeCode = list.length ? list.map(registrationCode).join("\n\n") : "// 注册示例，仅在本地定义接口\n" + registrationCode(exampleDefinition);
  inspect(null);
  for (const def of list) {
    const item = document.createElement("div");
    item.className = "notice";
    item.textContent = def.app + " · 已注册";
    const links = document.createElement("div");
    links.className = "actions";
    for (const kind of Object.keys(kinds)) {
      for (const key of Object.keys(def[kind] ?? {})) {
        const button = document.createElement("button");
        button.className = "link";
        button.textContent = kinds[kind][1] + " / " + key;
        Object.assign(button.dataset, { kind, app: def.app, key });
        links.append(button);
      }
    }
    item.append(links);
    $("#registered").append(item);
  }
}

function parseDefinition(text) {
  try { return JSON.parse(text.replace(/^\uFEFF/, "")); }
  catch { throw new Error("无法解析接口定义，请检查 JSON 格式。"); }
}

async function loadDefinition(input) {
  const file = input.files[0];
  input.value = "";
  if (!file) return;
  const def = parseDefinition(await file.text());
  if (!def || typeof def.app !== "string") throw new Error("请选择带有 app 字段的接口定义文件。");
  $("#definition").value = json(def);
}

function registerExtension() {
  const def = parseDefinition($("#definition").value);
  connection.client.registerApp(def);
  connection.extensions.unshift(def);
  extensionPanel();
  $("#registered").scrollIntoView({ block: "nearest" });
}

function fillList(preferred = "") {
  const group = selectedApp(), keyword = $("#search").value.trim().toLowerCase();
  const label = key => tab === "sets" ? group[key][0] + "  ·  " + key : key;
  const keys = Object.keys(group).filter(k => label(k).toLowerCase().includes(keyword)).sort();
  $("#endpoint").innerHTML = keys.map(k => option(k, label(k))).join("");
  if (keys.includes(preferred)) $("#endpoint").value = preferred;
  renderFields();
}

function selected() {
  const app = $("#app").value, key = $("#endpoint").value, group = selectedApp();
  if (!own(group, key)) throw new Error("请选择一个接口。");
  const [first, second] = group[key];
  const name = tab === "sets" ? first : key;
  const model = tab === "sets" ? second : first;
  const fields = Object.entries(catalog.schema[model]).filter(([, f]) => !f.apps || f.apps.includes(app));
  const path = connection.root + app + "/odata/" + name + (tab === "functions" ? "(function=@x)" : "");
  return { app, key, name, model, fields, path, session: connection, endpoint: connection.client.apps[app][tab][key] };
}

function describe(type, depth = 0) {
  const model = catalog.schema[type.replace(/\[\]$/, "")];
  if (Array.isArray(model)) return model.join(" | ");
  if (!model || depth > 1) return type;
  const fields = Object.entries(model).map(([key, f]) => key + ": " + describe(f.type, depth + 1));
  return "{ " + fields.join(", ") + " }" + (type.endsWith("[]") ? "[]" : "");
}

function renderFields() {
  $("#result").textContent = "";
  pageResult = null;
  if (!$("#endpoint").value) {
    $("#fields").innerHTML = '<p class="empty">没有匹配的接口，请修改筛选条件。</p>';
    activeCode = "";
    return inspect(null);
  }
  const op = selected(), isQuery = tab === "sets";
  const fields = op.fields.slice().sort((a, b) => Number(!!b[1].required) - Number(!!a[1].required));
  const schema = '<details><summary>' + (isQuery ? "字段与导航" : "参数说明 · * 为必填项") + " (" + fields.length +
    ')</summary><div class="catalog">' + fields.map(([key, field]) => info((field.required ? "* " : "") + key,
      isQuery ? (field.nav ? "导航 · " : "") + field.type.split(".").pop() : describe(field.type))).join("") + '</div></details>';
  const route = '<div class="hintline mono">' + escapeHtml(op.path) + '</div>';
  if (isQuery) {
    const has = key => fields.some(([k]) => key === k);
    const sorting = ["NId", "Id"].filter(has).join(", ");
    $("#fields").innerHTML = route +
      (has("Name") ? '<label class="label">名称包含<input type="search" id="term" placeholder="按 Name 筛选，可留空"></label>' : "") +
      '<label class="label">$filter<input id="filter" placeholder="例如 NId eq &apos;M-01&apos;，无需 URL 编码"></label>' +
      '<div class="pair"><label class="label">$select<input id="select" placeholder="字段名以逗号分隔"></label>' +
      '<label class="label">$orderby<input id="order" value="' + sorting + '" placeholder="例如 Id desc"></label></div>' +
      '<div class="pair"><label class="label">$expand<input id="expandFields" placeholder="导航属性以逗号分隔"></label>' +
      '<label class="label">每页条数<select id="size"><option>10</option><option>20</option><option>50</option><option>100</option></select></label></div>' +
      (fields.some(([k, f]) => k === "Facets" && f.nav) ? '<label class="toggle"><input type="checkbox" id="expand" checked>展开 Facets</label>' : "") + schema +
      '<div class="actions"><button id="run" class="btn primary">' + icon("search") + '查询</button><button id="url" class="btn">预览 URL</button></div>';
    activeCode = "const query = client.apps." + op.app + ".sets." + op.key + ".queryable();";
  } else {
    const required = Object.fromEntries(fields.filter(([, f]) => f.required).map(([key]) => [key, null]));
    const post = tab === "commands";
    $("#fields").innerHTML = route +
      (post ? '<div class="notice warn">此操作会调用真实 Command。执行前请核对权限、业务标识和参数，避免重复提交。</div>' : "") +
      '<label class="label">参数 JSON<textarea id="arguments" spellcheck="false" autocomplete="off"></textarea></label>' +
      '<div class="hintline">仅填写参数对象，无需外层包装。请补全必填项。Decimal 和大整数使用字符串。</div>' + schema +
      (post ? '<div><button class="btn primary" id="preview">检查并预览命令</button></div>' :
        '<div class="actions"><label>返回条数 <select id="top"><option>10</option><option>20</option><option>50</option><option>100</option></select></label>' +
        '<button class="btn primary" id="read">调用读取函数</button></div>');
    $("#arguments").value = json(required);
    activeCode = actionCode(op, required);
  }
  inspect(null);
}

function actionCode(op, input) {
  const call = tab === "commands" ? "sendCommand(input)" : "queryAsync(input, { top: " + $("#top").value + " })";
  return "const input = " + json(connection.forDisplay(input)) + ";\n\nconst result = await client.apps." +
    op.app + "\n  ." + tab + "." + op.key + "\n  ." + call + ";";
}

const list = selector => $(selector).value.split(",").map(s => s.trim()).filter(Boolean);
function buildQuery(page) {
  const op = selected(), size = Number($("#size").value);
  let query = op.endpoint.queryable();
  const lines = ["const query = client.apps." + op.app + ".sets." + op.key + ".queryable()"];
  function add(method, ...args) {
    query = query[method](...args);
    lines.push("  ." + method + "(" + args.map(a => JSON.stringify(a)).join(", ") + ")");
  }
  const term = $("#term")?.value.trim(), filter = $("#filter").value.trim();
  if (term) add("contains", "Name", term);
  if (filter) add("whereRaw", filter.replace(/^\$filter=/i, ""));
  const fields = list("#select"), expand = list("#expandFields");
  if ($("#expand")?.checked) expand.push("Facets");
  if (fields.length) add("select", ...fields);
  if (expand.length) add("includes", ...new Set(expand));
  list("#order").forEach((order, index) => {
    const match = order.match(/^(\S+)(?:\s+(asc|desc))?$/i);
    if (!match) throw new Error("排序格式应为字段名及可选的 asc 或 desc。");
    add((index ? "thenBy" : "orderBy") + (match[2]?.toLowerCase() === "desc" ? "Descending" : ""), match[1]);
  });
  activeCode = connection.forDisplay(lines.join("\n") + ";\n\nconst page = await query.toPageListAsync(" + page + ", " + size + ");");
  return { op, query, size, fields };
}

async function queryPage(page, preview = false) {
  const { op, query, size, fields } = buildQuery(page);
  inspect(null);
  if (preview) {
    $("#result").innerHTML = '<div class="notice mono"></div>';
    $("#result div").textContent = connection.forDisplay(query.skip((page - 1) * size).take(size).includeCount().toUrl(true));
    return;
  }
  operation = op;
  const result = await query.toPageListAsync(page, size, { signal: controller.signal });
  displayRows(result.value, page, size, result["@odata.count"], fields);
  connection.status = "读取成功";
  inspect(current);
}

function displayRows(data, page, size, count, fields = []) {
  const rows = connection.forDisplay(data);
  pageResult = rows;
  const columns = new Set(fields.filter(f => !f.includes("/")));
  for (const key of ["NId", "Name", "Revision", "Facets", "Id", "Val"])
    if (rows.some(row => own(row, key))) columns.add(key);
  for (const row of rows) for (const key of Object.keys(row)) columns.add(key);
  const cell = value => Array.isArray(value) ? "[" + value.length + "]" :
    value === undefined ? "—" : value !== null && typeof value === "object" ? json(value) : String(value);
  const table = rows.length ? '<div class="table"><table><thead><tr>' +
    [...columns].map(k => "<th>" + escapeHtml(k) + "</th>").join("") + '</tr></thead><tbody>' +
    rows.map((row, i) => '<tr data-index="' + i + '" tabindex="0">' +
      [...columns].map(k => "<td>" + escapeHtml(cell(row[k]).slice(0, 180)) + "</td>").join("") + "</tr>").join("") +
    '</tbody></table></div><div id="detail" class="facet"></div>' : '<p class="empty">没有匹配的记录。</p>';
  const known = /^\d+$/.test(String(count));
  const next = (known ? page * size < Number(count) : rows.length === size) && page * size <= 2147483647;
  $("#result").innerHTML = '<div class="between result-title"><h3>返回 ' + rows.length + ' 条</h3>' +
    (page ? '<div class="actions"><small>' + (known ? "共 " + count + " 条 · " : "") + "第 " + page + ' 页</small>' +
      '<button class="square" aria-label="上一页" data-page="' + (page - 1) + '"' + (page === 1 ? " disabled" : "") + '>' + icon("left") + '</button>' +
      '<button class="square" aria-label="下一页" data-page="' + (page + 1) + '"' + (next ? "" : " disabled") + '>' + icon("right") + '</button></div>' : "") +
    '</div>' + table;
  if (rows.length) selectRow(0);
}

function selectRow(index) {
  const row = pageResult[index];
  $$("tr[data-index]").forEach(el => el.classList.toggle("selected", Number(el.dataset.index) === index));
  const { Facets, ...rest } = row;
  const detail = $("#detail");
  detail.innerHTML = "<h3>第 " + (index + 1) + " 行 · 详情</h3>";
  if (Array.isArray(Facets)) {
    detail.innerHTML += Facets.length ? Facets.map(f => '<details open><summary>Facets · ' +
      escapeHtml(f.$facet?.split(".").pop() ?? "未知扩展") + '</summary><pre class="detail">' +
      escapeHtml(json(f)) + "</pre></details>").join("") : '<p class="note">Facets 为空集合。</p>';
  }
  detail.innerHTML += '<pre class="detail">' + escapeHtml(json(rest)) + "</pre>";
}

function prepareAction() {
  const op = selected();
  let input;
  try {
    input = JSON.parse($("#arguments").value, (_key, value) => {
      if (typeof value === "number" && !Number.isSafeInteger(value)) throw new RangeError();
      return value;
    });
  } catch (error) {
    throw new Error(error instanceof RangeError ? "请用 JSON 字符串填写小数或大整数，以保留精度。" : "请输入合法的参数 JSON 对象。");
  }
  const wire = catalog.serialize(op.model, input);
  activeCode = actionCode(op, input);
  inspect(null);
  op.input = input;
  if (tab === "commands") op.body = '{"command":' + wire + "}";
  op.display = connection.forDisplay(catalog.parse(op.body ?? wire));
  return op;
}

async function readFunction() {
  operation = prepareAction();
  const page = await operation.endpoint.queryAsync(operation.input, { top: Number($("#top").value) }, { signal: controller.signal });
  displayRows(page.value);
  connection.status = "读取成功";
  inspect(current, "response");
}

function previewCommand() {
  $("#result").textContent = "";
  pending = prepareAction();
  $("#confirmUrl").textContent = "POST " + connection.origin + pending.path;
  $("#confirmBody").textContent = json(pending.display);
  $("#confirmCommand").showModal();
}

function dismiss() {
  pending = null;
  $("#confirmCommand").close();
  $("#confirmBody").textContent = $("#confirmUrl").textContent = "";
}

async function submitCommand() {
  if (!pending || !$("#confirmCommand").open || connection !== pending.session) return;
  operation = pending;
  dismiss();
  operation.confirmed = true;
  const result = await operation.endpoint.sendCommand(operation.input, { signal: controller.signal });
  connection.status = "已连接";
  const output = $("#result");
  output.innerHTML = '<div class="notice' + (result.Succeeded ? "" : " warn") + '"></div>';
  output.firstChild.textContent = result.Succeeded ? "命令执行成功。" :
    "业务拒绝 · " + (current.result.Error?.ErrorMessage ?? "详见响应 JSON");
  inspect(current, "response");
}

async function run(action) {
  if (busy) return;
  busy = true;
  controller = new AbortController();
  const previous = records[0];
  $("#failure").hidden = true;
  try { await action(); }
  catch (error) {
    $("#failure").hidden = false;
    let message = error.message;
    if (connection && records[0] && records[0] !== previous) {
      const entry = records[0];
      if (entry.status !== 401) connection.status = "调用失败";
      if (entry.method === "POST") message = "命令未取得有效业务结果（" + entry.status + "）。请先核实现场执行状态，切勿直接重发。";
      else if (error.name === "AbortError") message = "已取消查询。";
      else if (error.name === "TimeoutError") message = "读取超时，请检查服务器连通性。";
      else if (entry.status === 401) message = "HTTP 401 · Token 无效或已过期，请在连接设置重新填写。";
      else if (entry.status === 403) message = "HTTP 403 · 当前身份缺少操作权限。";
      else if (entry.status === 404) message = "HTTP 404 · 请检查 OP 地址、PlantId 和 App 发布范围。";
      else if (entry.status === "未完成") message = "无法完成请求，请检查网络、HTTPS 证书、重定向和 CORS。直接打开的文件可能被服务端拒绝。";
      else message = "读取失败，请检查响应 JSON、路由及筛选条件。";
      inspect(entry, "response");
    }
    $("#failure").textContent = message;
  } finally {
    operation = null;
    busy = false;
    controller = null;
    $("#progress").hidden = true;
    panel.inert = false;
    panel.removeAttribute("aria-busy");
    updateStatus();
  }
}

async function copy() {
  const source = $("#source");
  try {
    await navigator.clipboard.writeText(source.textContent);
    $("#copy span").textContent = "已复制";
  } catch {
    const range = document.createRange();
    range.selectNodeContents(source);
    window.getSelection().removeAllRanges();
    window.getSelection().addRange(range);
    $("#copy span").textContent = "请手动复制";
  }
  setTimeout(() => { $("#copy span").textContent = "复制"; }, 1700);
}

$("#confirmCommand").addEventListener("cancel", dismiss);
document.addEventListener("click", event => {
  const button = event.target.closest("button");
  if (!button || button.disabled) return;
  if (button.id === "cancel") return controller?.abort();
  const data = button.dataset;
  run(() => {
    if (data.tab) return openTab(data.tab);
    if (data.kind) return openTab(data.kind, data.app, data.key);
    if (data.view) return inspect(current, data.view);
    if (data.record !== undefined) return inspect(records[data.record], "request");
    if (data.page) return queryPage(Number(data.page));
    switch (button.id) {
      case "settings": case "authStatus": return openTab("auth");
      case "importDefinition": return $("#definitionFile").click();
      case "example": $("#definition").value = json(exampleDefinition); return;
      case "register": return registerExtension();
      case "importSettings": return $("#configFile").click();
      case "manual": case "disconnect": clearSession(); return openTab("auth");
      case "connect": return applyConnection();
      case "run": case "url": return queryPage(1, button.id === "url");
      case "read": return readFunction();
      case "preview": return previewCommand();
      case "send": return submitCommand();
      case "back": return dismiss();
      case "reset": return location.reload();
      case "copy": return copy();
    }
  });
});
panel.addEventListener("click", event => {
  const row = event.target.closest("[data-index]");
  if (row) selectRow(Number(row.dataset.index));
});
panel.addEventListener("keydown", event => {
  if (event.key !== "Enter" || event.isComposing) return;
  if (event.target.matches("tr[data-index]")) selectRow(Number(event.target.dataset.index));
  else if (tab === "sets" && event.target.matches("#fields input:not([type=checkbox])")) run(() => queryPage(1));
});
panel.addEventListener("input", event => {
  if (event.target.id === "server") $("#httpWarning").hidden = !/^http:\/\//i.test(event.target.value.trim());
  if (event.target.id === "search") return fillList();
  if (event.target.closest("#fields")) {
    $("#result").textContent = "";
    pageResult = null;
    $("#failure").hidden = true;
  }
});
panel.addEventListener("change", event => run(() => {
  switch (event.target.id) {
    case "definitionFile": return loadDefinition(event.target);
    case "configFile": return importSettings(event.target);
    case "app": $("#search").value = ""; return fillList();
    case "endpoint": return renderFields();
  }
}));
window.addEventListener("pagehide", () => {
  controller?.abort();
  clearSession();
});
window.addEventListener("pageshow", event => {
  if (event.persisted) location.reload();
});
run(() => openTab("auth"));
