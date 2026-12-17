type ActionFailure = { ok: false; error: string };

export type ActionResult<T extends object = object> =
  ({ ok: true } & T) | ActionFailure;

export async function invokeAction<T extends { ok: true }>(
  action: Promise<T | ActionFailure>,
): Promise<T> {
  const result = await action;

  if (!result.ok) {
    throw new Error(result.error);
  }

  return result;
}
