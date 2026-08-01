import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IngresoVehiculo, RegistrarIngreso, RegistrarSalida } from '../models/ingreso.model';
import { Factura } from '../models/factura.model';
import { Respuesta } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class IngresoService {
  private apiUrl = 'http://localhost:5000/api/IngresoVehiculo';

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<IngresoVehiculo[]>> {
    return this.http.get<Respuesta<IngresoVehiculo[]>>(this.apiUrl);
  }

  obtenerActivos(): Observable<Respuesta<IngresoVehiculo[]>> {
    return this.http.get<Respuesta<IngresoVehiculo[]>>(`${this.apiUrl}/activos`);
  }

  registrarIngreso(dto: RegistrarIngreso): Observable<Respuesta<IngresoVehiculo>> {
    return this.http.post<Respuesta<IngresoVehiculo>>(`${this.apiUrl}/ingreso`, dto);
  }

  registrarSalida(dto: RegistrarSalida): Observable<Respuesta<Factura>> {
    return this.http.post<Respuesta<Factura>>(`${this.apiUrl}/salida`, dto);
  }
}
