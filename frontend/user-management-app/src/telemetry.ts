import { BatchSpanProcessor } from '@opentelemetry/sdk-trace-base';
import { WebTracerProvider } from '@opentelemetry/sdk-trace-web';
import { OTLPTraceExporter } from '@opentelemetry/exporter-trace-otlp-http';
import { resourceFromAttributes } from '@opentelemetry/resources';
import { ATTR_SERVICE_NAME } from '@opentelemetry/semantic-conventions';

import { registerInstrumentations } from '@opentelemetry/instrumentation';
import { FetchInstrumentation } from '@opentelemetry/instrumentation-fetch';
import { XMLHttpRequestInstrumentation } from '@opentelemetry/instrumentation-xml-http-request';

const telemetryInitFlag = '__userManagementAppTelemetryInitialized';

type TelemetryGlobal = typeof globalThis & {
  [telemetryInitFlag]?: boolean;
};

export function initializeTelemetry(): void {
  const telemetryGlobal = globalThis as TelemetryGlobal;

  if (telemetryGlobal[telemetryInitFlag]) {
    return;
  }

  telemetryGlobal[telemetryInitFlag] = true;

  const exporter = new OTLPTraceExporter({
    url: 'https://localhost:16175/v1/traces',
  });

  const provider = new WebTracerProvider({
    resource: resourceFromAttributes({
      [ATTR_SERVICE_NAME]: 'user-management-app',
    }),
    spanProcessors: [new BatchSpanProcessor(exporter)],
  });

  provider.register();

  registerInstrumentations({
    tracerProvider: provider,
    instrumentations: [
      new FetchInstrumentation(),
      new XMLHttpRequestInstrumentation(),
    ],
  });
}