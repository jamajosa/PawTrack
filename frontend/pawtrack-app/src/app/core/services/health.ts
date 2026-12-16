import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface HealthResponse {
  status: string;
  application: string;
}

// Angular maakt automatisch één exemplaar van deze service aan voor de hele app.
// Je hoeft hem dus nergens in een providers-lijst te zetten.
@Injectable({
  providedIn: 'root',
})
export class Health {
  // Haalt HttpClient op via inject(); zo hoeft de constructor niet te worden gebruikt.
  private readonly http = inject(HttpClient);

  // Geeft een Observable terug; er wordt pas een verzoek gedaan als iemand subscribe() aanroept.
  getHealth(): Observable<HealthResponse> {
    return this.http.get<HealthResponse>(`${environment.apiUrl}/health`);
  }
}
