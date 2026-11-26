import { Elysia, t } from "elysia";
import { hostname } from "node:os";

const HealthSchema = t.Object({
  now: t.String({ description: "Current UTC timestamp." }),
  serverName: t.String({ description: "Host machine name." }),
});

const healthService = {
  getStatus: () => ({
    now: new Date().toISOString(),
    serverName: hostname(),
  }),
};

export const healthModule = new Elysia()
  .model("HealthStatus", HealthSchema)
  .decorate("health", healthService)
  .get("/health", ({ health }) => health.getStatus(), {
    detail: { tags: ["Health"], summary: "Health Status" },
    response: "HealthStatus",
  });
