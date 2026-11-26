import { createContact } from "./api/generated/clients/createContact";
import { listContacts } from "./api/generated/clients/listContacts";

export async function demo() {
  const { data: created } = await createContact({
    body: { firstName: "Charles", lastName: "Babbage" },
  });

  const { data: contacts } = await listContacts();
  return { created, contacts };
}
