import { AlertPayload } from '@khiemng/mf-alert-contract';

let alertBus: { emit: (alert: AlertPayload) => void } | undefined;
let loading = false;
const queue: AlertPayload[] = [];

async function loadBus() {
  if (alertBus || loading) return;
  loading = true;

  try {
    const module = await import('mf-host/AlertBus');
    alertBus = module.default;

    // flush queue
    if (alertBus) {
      queue.splice(0).forEach(a => alertBus!.emit(a));
    }
  } catch (err) {
    console.error('Cannot load AlertBus from host', err);
  } finally {
    loading = false;
  }
}

/**
 * Emits an alert event using the alert bus. If the alert bus is not yet available,
 * the alert is queued and the bus is loaded.
 *
 * @param alert - The alert payload to emit or queue.
 */
export function emitAlert(alert: AlertPayload) {
  if (alertBus) {
    alertBus.emit(alert);
  } else {
    queue.push(alert);
    loadBus();
  }
}
