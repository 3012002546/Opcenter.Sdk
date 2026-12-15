const client = OpcenterSdk.createClient({ baseUrl: "https://op.example.com", getAccessToken: () => "offline" });
const materials = client.apps.PICore.sets.Materials.queryable().includes("Facets");
const urls: string[] = [materials.toUrl(true), OpcenterSdk.Material.queryable().contains("Name", "abc").toUrl()];
async function consume(id: string) {
  const row = await materials.firstOrDefaultAsync();
  const facet: string | null | undefined = row?.Facets?.[0]?.$facet;
  const result = await client.apps.Material.commands.UpdateMaterial.sendCommand({ Id: id, Name: "sample" });
  const ok: boolean = result.Succeeded;
  const keys = await client.apps.Configuration.functions.GetConfigurationKeyList.queryAsync({ ConfigurationAppDomain_Id: id });
  return [facet, ok, keys.value[0]?.Val];
}
// @ts-expect-error Missing required identifier
client.apps.Material.commands.UpdateMaterial.sendCommand({ Name: "sample" });
// @ts-expect-error Unknown projection
materials.select("UnknownColumn");

const site = client.registerApp({
  app: "Site",
  sets: { Items: { name: "SiteItem", fields: { NId: "String", Qty: "Decimal" } } },
  commands: { RegisterItem: { input: { NId: { type: "String", required: true },
    Lines: { many: true, fields: { Qty: "Decimal" } } } } },
  functions: { FindItem: { input: { NId: "String" }, output: { Active: "Boolean" } } }
});
async function useExtension() {
  const row = await site.sets.Items.queryable().where("NId", "eq", "A").firstOrDefaultAsync();
  const qty: string | null | undefined = row?.Qty;
  const ok: boolean = (await site.commands.RegisterItem.sendCommand({ NId: "A", Lines: [{ Qty: "2" }] })).Succeeded;
  const active: boolean | null | undefined = (await site.functions.FindItem.queryAsync({ NId: "A" })).value[0].Active;
  return [qty, ok, active];
}
// @ts-expect-error Unknown extension field
site.sets.Items.queryable().select("Missing");
// @ts-expect-error Required NId missing
site.commands.RegisterItem.sendCommand({});
// @ts-expect-error Decimal requires a string
site.commands.RegisterItem.sendCommand({ NId: "A", Lines: [{ Qty: 1.5 }] });
