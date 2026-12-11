import { MessageService } from 'primeng/api';

/**
 * The API answers HTTP 200 even when nothing was saved and reports the outcome in
 * `isSuccess`. Call this first in every save/delete `next` handler: it shows the
 * error message and returns true when the operation failed.
 */
export function apiFailed(
  res: any,
  messages: MessageService,
  fallback = 'The data was not saved. Please try again.',
): boolean {
  if (res?.isSuccess !== false) return false;

  messages.add({
    severity: 'error',
    summary: 'Error',
    detail: res.notificationMessage || res.errors?.[0] || fallback,
    life: 5000,
  });
  return true;
}
