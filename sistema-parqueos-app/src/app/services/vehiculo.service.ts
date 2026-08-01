import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Vehiculo, TipoVehiculo } from '../models/vehiculo.model';
import { Respuesta } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class VehiculoService {
  private apiUrl = 'http://localhost:5000/api/Vehiculo';
  private tipoUrl = 'http://localhost:5000/api/TipoVehiculo';

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Vehiculo[]>> {
    return this.http.get<Respuesta<Vehiculo[]>>(this.apiUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Vehiculo>> {
    return this.http.get<Respuesta<Vehiculo>>(`${this.apiUrl}/${id}`);
  }

  crear(vehiculo: Vehiculo): Observable<Respuesta<Vehiculo>> {
    return this.http.post<Respuesta<Vehiculo>>(this.apiUrl, vehiculo);
  }

  actualizar(id: number, vehiculo: Vehiculo): Observable<Respuesta<boolean>> {
    return this.http.put<Respuesta<boolean>>(`${this.apiUrl}/${id}`, vehiculo);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.apiUrl}/${id}`);
  }

  obtenerTiposVehiculo(): Observable<Respuesta<TipoVehiculo[]>> {
    return this.http.get<Respuesta<TipoVehiculo[]>>(this.tipoUrl);
  }
}
