import { Elysia, t, type Static } from "elysia";

const CandidateSchema = t.Object({
  email: t.String({ format: "email" }),
  yoe: t.Integer({ minimum: 0, maximum: 50 }),
});

type Candidate = Static<typeof CandidateSchema>;

const candidateFormatter = {
  format: (c: Candidate) => ({
    ...c,
    label: `${c.email} (${c.yoe} years)`,
  }),
};

export const candidatesModule = new Elysia({ prefix: "/candidates" })
  .decorate("formatter", candidateFormatter)
  .onAfterHandle(({ set }) => {
    set.headers["X-Module"] = "candidates";
  })
  .post(
    "/",
    ({ body, formatter, status }) => status(201, formatter.format(body)),
    {
      body: CandidateSchema,
      beforeHandle: ({ body, status }) => {
        if (body.email === "ada@example.com") {
          return status(409, { error: "Email is already taken." });
        }
      },
    }
  );
