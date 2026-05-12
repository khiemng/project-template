// alert-types.ts
export const ALERT_TYPE = {
  SUCCESS: 'success',
  INFO: 'info',
  WARNING: 'warning',
  ERROR: 'danger',
} as const;

export type AlertType =
  typeof ALERT_TYPE[keyof typeof ALERT_TYPE];
