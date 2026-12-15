window.check = async ({ fixture: f, base, cross }) => {
  const sdk = window.OpcenterSdk;
  let checks = 0;
  function ok(value, message) {
    if (!value) throw new Error(message);
    checks++;
  }
  async function fails(run, test = e => e instanceof TypeError) {
    try { await run(); } catch (e) { ok(test(e), "Unexpected rejection " + e); return; }
    throw new Error("Expected rejection: " + run);
  }
  const query = client => client.Material.queryable().includes("Facets").contains("Name", f.filter);
  sdk.configure({ baseUrl: base, plantId: "Line 1", accessToken: "same" });
  ok(query(sdk).toUrl(true) === base + f.query, "query encoding");
  const row = (await query(sdk).toListAsync())[0];
  ok(row.Name === null && !("Revision" in row) && row.Facets.length === 0, "absent/null/empty");
  const other = sdk.createClient({ baseUrl: cross, plantId: "Line 1", accessToken: "cross" });
  await query(other).toListAsync();
  await fails(() => sdk.createClient({ baseUrl: cross, plantId: "blocked", accessToken: "blocked" })
    .Material.queryable().toListAsync(), e => e instanceof sdk.RequestError && !e.status);

  const calls = [], events = [];
  let respond, providers = 0;
  const nativeFetch = window.fetch;
  window.fetch = async (url, options) => {
    calls.push({ url, ...options });
    return respond(url, options);
  };
  const reply = (body, status = 200) => new Response(typeof body === "string" ? body : JSON.stringify(body), { status });
  const client = sdk.createClient({
    baseUrl: base, plantId: "Line 1", retryUnauthorized: true,
    async getAccessToken({ refresh }) {
      providers++;
      return refresh ? "fresh" : "expired";
    },
    onSending(event) { events.push(event); throw new Error("ignore logger failure"); },
    onCompleted(event) { events.push(event); }
  });
  try {
    const q = client.Material.queryable();
    const pic = client.apps.PICore.sets.Materials.queryable();
    ok(pic.includes("Facets").toUrl(true).includes("/PICore/odata/MAT_Material?"), "App route");
    await fails(() => pic.includes("Properties"));
    await fails(() => q.includes("Properties/Facets"));
    await fails(() => q.where("Name", "eq or true", "unsafe"));
    ok(q.where("IsCurrent", "eq", false).where("Revision", "ne", null).orderBy("Name").thenByDescending("Id")
      .skip(2).take(4).select("Id", "Name").includeCount().toUrl() ===
      "$filter=%28IsCurrent%20eq%20false%29%20and%20%28Revision%20ne%20null%29&$orderby=Name%2CId%20desc&$skip=2&$top=4&$select=Id%2CName&$count=true", "options");
    ok(!calls.length && !providers && q.toUrl() === "", "lazy immutable query");
    ok(q.whereRaw("Name eq 'A&B'").toUrl() === "$filter=Name%20eq%20%27A%26B%27", "raw filter stays a single option");
    await fails(() => q.whereRaw(" "));
    respond = (_, o) => o.headers.Authorization === "Bearer expired" ? reply(f.error, 401) : reply(f.rows);
    await Promise.all([q.toListAsync(), q.toListAsync()]);
    ok(providers === 2 && calls.length === 4, "coalesced refresh");
    const update = client.apps.Material.commands.UpdateMaterial;
    const args = { id: f.id, name: "sample", Description: null };
    await fails(() => update.sendCommand({ Name: "missing" }));
    await fails(() => update.sendCommand({ ...args, Id: f.id }));
    await fails(() => update.sendCommand({ ...args, id: "bad" }));
    await fails(() => update.sendCommand({ ...args, extra: 1 }));
    ok(calls.length === 4, "local validation");
    respond = () => reply(f.failure);
    const result = await update.sendCommand(args);
    const post = calls.at(-1);
    ok(post.method === "POST" && post.url === base + f.command &&
      post.body === JSON.stringify(f.body) && !result.Succeeded && result.Error.ErrorCode === 42, "command");
    const fn = client.apps.Configuration.functions.GetConfigurationKeyList;
    const input = { ConfigurationAppDomain_Id: f.id };
    await fails(() => fn.queryAsync(input, { "@x": "collision" }));
    await fails(() => fn.queryAsync(input, { top: 1, $top: 2 }));
    respond = () => reply(f.keys);
    const keys = await fn.queryAsync(input, { top: 1 });
    ok(calls.at(-1).url === base + f.function && keys.value[0].IsProtected === false, "reading function");
    ok(events.every(e => !e.url.includes("?") && !e.body && !e.headers) &&
      events.at(-1).requestId === events.at(-2).requestId, "redacted events");

    const known = "Siemens.OpcenterEX.FN.MasterData.MaterialLabeling_MS.MSModel.DataModel.MaterialLabeling";
    respond = url => url.endsWith("?more=1") ? reply({ value: [{}, {}] }) :
      reply({ value: [{ Id: f.id, Facets: [{ EntityType: known }, { EntityType: "custom" }, { IsDeleted: 1 }] }],
        "@odata.count": 9, "@odata.nextLink": "?more=1" });
    const page = await q.includes("Facets").toPageListAsync(2, 2);
    const [first, unknown] = page.value[0].Facets;
    ok(first.$facet === known && first.Material_Id === f.id && first.Material === page.value[0] &&
      unknown.$facet === null && unknown.EntityType === "custom" && page.value[0].Facets.length === 2, "facets");
    ok(page.value.length === 2 && page["@odata.count"] === 9 && !("Facets" in page.value[1]), "page limit");
    for (const next of [cross, "/another", q.toUrl(true)]) {
      const before = calls.length;
      respond = () => reply({ value: [], "@odata.nextLink": next });
      await fails(() => q.toListAsync());
      ok(calls.length === before + 1, "blocked continuation");
    }
    respond = () => reply('{"value":[{"ConcurrencyVersion":9007199254740993}],"@odata.count":9007199254740995}');
    ok(await q.skip(1).countAsync() === "9007199254740994" && await q.skip(1).take(2).countAsync() === 2 &&
      (await q.firstOrDefaultAsync()).ConcurrencyVersion === "9007199254740993", "Int64 read");
    respond = () => reply('{"value":[{"Quantity":{"QuantityValue":123.456789012345678901}}]}');
    const work = await client.WorkOrder.queryable().firstOrDefaultAsync();
    ok(work.Quantity.QuantityValue === "123.456789012345678901", "nested decimal read");
    respond = () => reply({ Succeeded: true });
    const cmd = client.apps.OPCUAHandshakeForPR.commands.ErrorMgtDownloadWorkOrder;
    await fails(() => cmd.sendCommand({ MessageId: 9007199254740992 }));
    await cmd.sendCommand({ MessageId: "9007199254740993" });
    ok(calls.at(-1).body.includes(":9007199254740993"), "Int64 write");
    await client.apps.PICore.commands.AddWorkOrderOperationMaterialRequirementsToWorkOrderOperation.sendCommand(
      { ScalingRatio: "0.123456789012345678901", WorkOrderOperationId: f.id, IsCommandCalledFromCreateWorkOrder: false });
    ok(calls.at(-1).body.includes(":0.123456789012345678901") && calls.at(-1).body.includes(":false"), "decimal write");
    ok(q.where("CreatedOn", "gt", "2026-01-01T01:00:00+08:00").toUrl().includes("%2B08%3A00"), "offset");
    await fails(() => q.where("CreatedOn", "gt", "2026-01-01"));
    respond = () => reply(f.error, 401);
    const before = calls.length;
    await fails(() => update.sendCommand(args), e => e.status === 401 && e.code === "denied" && !!e.requestId);
    ok(calls.length === before + 1, "POST never replayed");
    await fails(() => q.toListAsync(), e => e.status === 401);
    ok(calls.length === before + 3, "GET retries once");
    ok(calls.at(-2).headers.Authorization === "Bearer fresh", "next call refreshes rejected command token");
    respond = () => reply({});
    await fails(() => update.sendCommand(args), e => e instanceof sdk.RequestError);
    await fails(() => q.toListAsync({ signal: AbortSignal.abort() }), e => e.name === "AbortError");
    respond = (_, o) => new Promise((_, reject) => o.signal.addEventListener("abort", () => reject(o.signal.reason)));
    await fails(() => q.toListAsync({ timeoutMs: 10 }), e => e.name === "TimeoutError");

    const start = calls.length;
    const inputFields = { NId: { type: "String", required: true }, Qty: "Decimal" };
    const def = {
      app: "Site",
      sets: { Items: { name: "SiteItem", fields: {
        NId: "String", Qty: "Decimal", Lines: { fields: { No: "Int32" }, many: true, nav: true }
      } } },
      functions: { FindItem: { input: inputFields, output: { Qty: "Decimal" } } },
      commands: { RegisterItem: { input: {
        ...inputFields, Lines: { fields: { Code: { type: "Int64", required: true } }, many: true }
      }, output: { Qty: "Decimal" } } }
    };
    const site = client.registerApp(def);
    def.sets.Items.name = "Renamed";
    inputFields.NId.required = false;
    ok(site === client.apps.Site && !other.apps.Site && !sdk.apps.Site, "client-local extensions");
    ok(sdk.registerApp({ app: "Site", sets: { Items: { fields: { Code: "String" } } } })
      .sets.Items.queryable().select("Code").toUrl(true).includes("/Site/odata/Items?"), "shared client registration");
    await fails(() => site.sets.Items.queryable().select("Code"));
    const local = site.sets.Items.queryable().where("Qty", "gt", "1.25").includes("Lines");
    const siteRoot = base + "/sit-svc/Line%201/Application/Site/odata/";
    ok(local.toUrl(true) === siteRoot + "SiteItem?$filter=Qty%20gt%201.25&$expand=Lines", "extension query and snapshot");
    await fails(() => site.commands.RegisterItem.sendCommand({ NId: "A", Lines: [{}] }));
    await fails(() => site.functions.FindItem.queryAsync({}));
    await fails(() => client.registerApp({ app: "Site", sets: { Other: { name: "siteitem", fields: {} } } }));
    await fails(() => client.registerApp({ app: "Material", commands: { updatematerial: {} } }));
    await fails(() => client.registerApp({ app: "Site", commands: { Partial: {} }, functions: { FindItem: {} } }));
    await fails(() => client.registerApp({ app: "Site", commands: { Bad: { input: { Name: "str" } } } }));
    await fails(() => client.registerApp({ app: "../Other", commands: { Post: {} } }));
    await fails(() => client.registerApp({ app: "Site", sets: { Custom: { name: "A?b=1", fields: {} } } }));
    await fails(() => client.registerApp({ app: "Site", commands: { Bad: { url: "https://example.com" } } }));
    await fails(() => client.registerApp(JSON.parse('{"app":"Site","functions":{"__proto__":{}}}')));
    await fails(() => client.registerApp({ app: "Site", functions: { constructor: {} } }));
    ok(!site.commands.Partial && !site.commands.Bad && client.apps.Material.commands.UpdateMaterial === update &&
      calls.length === start, "registration and validation are atomic and local");
    const extra = client.registerApp({ app: "Material", functions: { LocalLookup: {} } });
    ok(extra.sets.Materials === client.Material && !other.apps.Material.functions.LocalLookup, "append to existing app");
    client.registerApp({ app: "Site", sets: { Notes: { fields: {
      Code: "String", Facets: { fields: { Qty: "Decimal" }, many: true, nav: true }
    } } } });
    respond = () => reply({ value: [{ Code: "A", Facets: [{ Qty: 3 }, { IsDeleted: 1 }] }] });
    const note = await site.sets.Notes.queryable().includes("Facets").firstOrDefaultAsync();
    ok(note.Facets.length === 1 && note.Facets[0].Qty === "3" && note.Facets[0].$facet === null, "custom root facets");
    ok(await site.sets.Notes.queryable().anyAsync() && !calls.at(-1).url.includes("$select=Id"), "custom set without Id");
    respond = () => reply({ value: [{ Qty: 2, Lines: [{ No: 1 }] }] });
    const items = await local.toPageListAsync(2, 5);
    ok(items.value[0].Qty === "2" && calls.at(-1).url.includes("$skip=5") && calls.at(-1).headers.Authorization === "Bearer fresh",
      "custom paging, decimal and auth");
    const found = await site.functions.FindItem.queryAsync({ NId: "中&A" }, { top: 1 });
    const findUrl = new URL(calls.at(-1).url);
    ok(found.value[0].Qty === "2" && calls.at(-1).method === "GET" &&
      findUrl.href.startsWith(siteRoot + "FindItem(function=@x)?") &&
      JSON.parse(findUrl.searchParams.get("@x")).NId === "中&A" && findUrl.searchParams.get("$top") === "1", "custom function");
    respond = () => reply({ Succeeded: true, Qty: 3 });
    const resultExt = await site.commands.RegisterItem.sendCommand({
      nid: "A", Qty: "1.0000000000000001", Lines: [{ Code: 9007199254740993n }]
    });
    ok(resultExt.Succeeded && resultExt.Qty === "3" && calls.at(-1).url === siteRoot + "RegisterItem" &&
      calls.at(-1).method === "POST" && calls.at(-1).body ===
      '{"command":{"NId":"A","Qty":1.0000000000000001,"Lines":[{"Code":9007199254740993}]}}', "custom command wire types");
    respond = () => reply(f.error, 401);
    const sent = calls.length;
    await fails(() => site.commands.RegisterItem.sendCommand({ NId: "A" }), e => e.status === 401);
    ok(calls.length === sent + 1, "custom command never replayed");
    return checks;
  } finally {
    window.fetch = nativeFetch;
  }
};
