import { AlertType } from './alert-types';
export interface AlertPayload {
    type: AlertType;
    message: string;
}
