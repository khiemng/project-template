import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';
import { AlertPayload } from '@khiemng/mf-alert-contract';

@Injectable({
  providedIn: 'root',
})
export class HostAlertBus {
  private alertSubject = new Subject<AlertPayload>();
  public alerts$ = this.alertSubject.asObservable();

  emit(alert: AlertPayload) {
    console.log('HostAlertBus received alert:', alert);
    this.alertSubject.next(alert);
  }
}

interface MfHostGlobal {
  __mfHostAlertBus?: HostAlertBus;
}

const g = globalThis as MfHostGlobal;
g.__mfHostAlertBus ??= new HostAlertBus();
const hostAlertBus: HostAlertBus = g.__mfHostAlertBus;
export default hostAlertBus;
