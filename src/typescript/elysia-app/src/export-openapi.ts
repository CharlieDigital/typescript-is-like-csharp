import { writeFileSync } from "node:fs";
import { toOpenAPISchema } from "@elysiajs/openapi";
import { app } from "./app";
import { openApiDocumentation } from "./setup/setup-http";

const outPath = process.argv[2] ?? "openapi.json";

// toOpenAPISchema returns only { paths, components }; wrap it in a full
// OpenAPI document so generators like Kubb validate it cleanly.
const { paths, components } = toOpenAPISchema(app);
const openApiSchema = {
  openapi: "3.0.3",
  ...openApiDocumentation,
  paths,
  components,
};

writeFileSync(outPath, JSON.stringify(openApiSchema, null, 2));
console.log(`Exported OpenAPI document to ${outPath}`);
