import { AlertPayload } from './alert-payload';
export interface AlertBus {
    emit(alert: AlertPayload): void;
    on(handler: (alert: AlertPayload) => void): void;
}
