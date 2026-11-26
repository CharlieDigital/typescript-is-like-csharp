import { treaty } from "@elysiajs/eden";
import type { App } from "./app";

const api = treaty<App>("http://localhost:3003");
console.log(await api.health.get());
console.log(await api.increment({ count: 41 }).get({ query: { by: 1 } }));
console.log(await api.candidates.post({ email: "charles@example.com", yoe: 12 }));
