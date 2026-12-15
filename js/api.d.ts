declare namespace OpcenterSdk {
  interface RequestOptions {
    signal?: AbortSignal;
    timeoutMs?: number;
  }
  interface RequestEvent {
    readonly requestId: string;
    readonly url: string;
    readonly method: "GET" | "POST";
    readonly status?: number;
  }
  class RequestError extends Error implements RequestEvent {
    requestId: string;
    url: string;
    method: "GET" | "POST";
    status?: number;
    code?: string | number;
    detail?: string;
    payload?: unknown;
    cause?: unknown;
  }
  interface Config {
    baseUrl: string;
    plantId?: string;
    accessToken?: string;
    getAccessToken?: (context: { refresh: boolean }) => string | Promise<string>;
    retryUnauthorized?: boolean;
    timeoutMs?: number;
    onSending?: (event: RequestEvent) => void;
    onCompleted?: (event: RequestEvent) => void;
  }
  function configure(config: Config): void;
  function createClient(config: Config): Client;

  type Scalar = "String" | "Guid" | "Boolean" | "Int16" | "Int32" | "Int64" | "Decimal" |
    "DateTimeOffset" | "TimeSpan" | "Base64" | "JsonElement";
  interface Fields {
    [key: string]: Scalar | (({ type: Scalar; fields?: never } | { fields: Fields; type?: never }) &
      { required?: boolean; nav?: boolean; many?: boolean });
  }
  interface ActionDefinition { input?: Fields; output?: Fields }
  interface AppDefinition {
    app: string;
    sets?: Record<string, { name?: string; fields: Fields }>;
    commands?: Record<string, ActionDefinition>;
    functions?: Record<string, ActionDefinition>;
  }
  type ScalarValue<T, Input> = T extends "Boolean" ? boolean : T extends "Int16" | "Int32" ? number :
    T extends "Int64" ? number | string | (Input extends true ? bigint : never) :
    T extends "JsonElement" ? unknown : string;
  type Single<F, Input> = F extends { fields: infer Nested } ? Row<Nested, Input> :
    ScalarValue<F extends { type: infer T } ? T : F, Input>;
  type Value<F, Input> = F extends { many: true } ? Array<Single<F, Input>> : Single<F, Input>;
  type Row<F, Input = false> = {
    -readonly [K in keyof F as F[K] extends { required: true } ? K : never]-?: Value<F[K], Input>
  } & {
    -readonly [K in keyof F as F[K] extends { required: true } ? never : K]?: Value<F[K], Input> | null
  };
  type RegisteredApp<D extends AppDefinition> = {
    readonly sets: { [K in keyof D["sets"]]: D["sets"][K] extends { fields: infer F } ? EntitySet<Row<F>> : never };
    readonly commands: { [K in keyof D["commands"]]: D["commands"][K] extends infer A extends ActionDefinition ?
      Command<Row<A["input"], true>, Row<A["output"]> & { Succeeded: boolean; Error?: unknown }> : never };
    readonly functions: { [K in keyof D["functions"]]: D["functions"][K] extends infer A extends ActionDefinition ?
      ReadingFunction<Row<A["input"], true>, Row<A["output"]>> : never };
  };
  /** Adds endpoints to the current client. Existing entries cannot be replaced. */
  function registerApp<const D extends AppDefinition>(definition: D): RegisteredApp<D>;
  interface Client { readonly registerApp: typeof registerApp }

  interface Page<T> {
    value: T[];
    "@odata.count"?: number | string;
    "@odata.nextLink"?: string;
  }
  interface Command<I, O> {
    sendCommand(input: I, options?: RequestOptions): Promise<O>;
  }
  interface ReadingFunction<I, O> {
    queryAsync(input: I, query?: Record<string, string | number | boolean>, options?: RequestOptions): Promise<Page<O>>;
  }
  interface EntitySet<T> {
    queryable(): Query<T>;
  }
  type Field<T> = (keyof T & string) | `${keyof T & string}/${string}`;
  interface Query<T> {
    /** Unencoded OData expression, without the $filter prefix. */
    whereRaw(expression: string): Query<T>;
    where(name: Field<T>, op: "eq" | "ne" | "gt" | "ge" | "lt" | "le", value: unknown): Query<T>;
    contains(name: Field<T>, text: string): Query<T>;
    orderBy(name: Field<T>): Query<T>;
    orderByDescending(name: Field<T>): Query<T>;
    thenBy(name: Field<T>): Query<T>;
    thenByDescending(name: Field<T>): Query<T>;
    skip(count: number): Query<T>;
    take(count: number): Query<T>;
    select(...names: Field<T>[]): Query<T>;
    includes(...names: Field<T>[]): Query<T>;
    includeCount(): Query<T>;
    toUrl(absolute?: boolean): string;
    pages(options?: RequestOptions): AsyncIterable<Page<T>>;
    toPageAsync(options?: RequestOptions): Promise<Page<T>>;
    toPageListAsync(index: number, length: number, options?: RequestOptions): Promise<Page<T>>;
    toListAsync(options?: RequestOptions): Promise<T[]>;
    firstOrDefaultAsync(options?: RequestOptions): Promise<T | null>;
    countAsync(options?: RequestOptions): Promise<number | string>;
    anyAsync(options?: RequestOptions): Promise<boolean>;
  }
