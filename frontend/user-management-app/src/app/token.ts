import { InjectionToken } from '@angular/core';
import type { Observable } from 'rxjs';

export const HOST_TOKEN = new InjectionToken<Observable<string | null>>('HOST_TOKEN');
