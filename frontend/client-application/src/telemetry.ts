import { BatchSpanProcessor } from '@opentelemetry/sdk-trace-base';
import { WebTracerProvider } from '@opentelemetry/sdk-trace-web';
import { OTLPTraceExporter } from '@opentelemetry/exporter-trace-otlp-http';
import { resourceFromAttributes } from '@opentelemetry/resources';
import { ATTR_SERVICE_NAME } from '@opentelemetry/semantic-conventions';

import { registerInstrumentations } from '@opentelemetry/instrumentation';
import { FetchInstrumentation } from '@opentelemetry/instrumentation-fetch';
import { XMLHttpRequestInstrumentation } from '@opentelemetry/instrumentation-xml-http-request';
import { environment } from './environments/environment';

const telemetryInitFlag = '__clientApplicationTelemetryInitialized';

interface FrontendTelemetryConfig {
  enabled: boolean;
  exporterUrl: string | null;
  serviceName: string;
  serviceNamespace: string;
  deploymentEnvironment: string;
}

interface TelemetryGlobalState {
  [telemetryInitFlag]?: boolean;
}

function getTelemetryConfig(): FrontendTelemetryConfig {
  return environment.telemetry;
}

export function initializeTelemetry(): void {
  const telemetryGlobal = globalThis as typeof globalThis & TelemetryGlobalState;

  if (telemetryGlobal[telemetryInitFlag]) {
    return;
  }

  telemetryGlobal[telemetryInitFlag] = true;

  const telemetry = getTelemetryConfig();

  if (!telemetry.enabled || !telemetry.exporterUrl) {
    return;
  }

  const exporter = new OTLPTraceExporter({
    url: telemetry.exporterUrl,
  });

  const provider = new WebTracerProvider({
    resource: resourceFromAttributes({
      [ATTR_SERVICE_NAME]: telemetry.serviceName,
      'service.namespace': telemetry.serviceNamespace,
      'deployment.environment.name': telemetry.deploymentEnvironment,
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

// const tracer = provider.getTracer('client-application');

// const span = tracer.startSpan(
//   'client-application-mf-loaded'
// );

// span.setAttribute('test', true);

// span.end();