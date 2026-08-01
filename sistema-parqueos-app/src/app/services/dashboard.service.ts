import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DashboardResumen, Respuesta } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  private apiUrl = 'http://localhost:5000/api/Dashboard';

  constructor(private http: HttpClient) {}

  obtenerResumen(): Observable<Respuesta<DashboardResumen>> {
    return this.http.get<Respuesta<DashboardResumen>>(this.apiUrl);
  }
}
