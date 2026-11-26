import { Elysia } from "elysia";
import { openapi } from "@elysiajs/openapi";

export const openApiDocumentation = {
  info: {
    title: "Elysia Sample API",
    description: "OpenAPI document for the Elysia comparison sample.",
    version: "1.0.0",
  },
};

export const setupHttp = new Elysia({ name: "setup-http" }).use(
  openapi({
    path: "/scalar",
    documentation: openApiDocumentation,
  })
);
