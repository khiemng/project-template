export {};

declare global {
  interface Window {
    bootstrap?: {
      Modal: new (element: HTMLElement) => { show: () => void };
    };
  }
}
