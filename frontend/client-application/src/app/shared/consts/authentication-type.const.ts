export const AUTHENTICATION_TYPES = {
  WINDOWS: 'Windows',
  LOCAL: 'Local',
} as const;

export type AuthenticationType = typeof AUTHENTICATION_TYPES[keyof typeof AUTHENTICATION_TYPES];
