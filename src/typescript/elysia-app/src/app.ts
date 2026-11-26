import { Elysia, t } from "elysia";
import { setupHttp } from "./setup/setup-http";
import { healthModule } from "./modules/health";
import { candidatesModule } from "./modules/candidates";

export const app = new Elysia()
  .use(setupHttp)
  .get("/", () => "Hello, World!")
  .get(
    "/increment/:count",
    ({ params, query }) => ({ count: params.count + (query.by ?? 1) }),
    {
      params: t.Object({ count: t.Integer() }),
      query: t.Object({ by: t.Optional(t.Integer({ default: 1 })) }),
    }
  )
  .use(healthModule)
  .use(candidatesModule);

export type App = typeof app;
