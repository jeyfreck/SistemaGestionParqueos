import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Parqueo } from '../models/parqueo.model';
import { EspacioParqueo } from '../models/espacio-parqueo.model';
import { Respuesta } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class ParqueoService {
  private apiUrl = 'http://localhost:5000/api/Parqueo';
  private espacioUrl = 'http://localhost:5000/api/EspacioParqueo';

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Parqueo[]>> {
    return this.http.get<Respuesta<Parqueo[]>>(this.apiUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Parqueo>> {
    return this.http.get<Respuesta<Parqueo>>(`${this.apiUrl}/${id}`);
  }

  crear(parqueo: Parqueo): Observable<Respuesta<Parqueo>> {
    return this.http.post<Respuesta<Parqueo>>(this.apiUrl, parqueo);
  }

  actualizar(id: number, parqueo: Parqueo): Observable<Respuesta<boolean>> {
    return this.http.put<Respuesta<boolean>>(`${this.apiUrl}/${id}`, parqueo);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.apiUrl}/${id}`);
  }

  obtenerEspacios(): Observable<Respuesta<EspacioParqueo[]>> {
    return this.http.get<Respuesta<EspacioParqueo[]>>(this.espacioUrl);
  }

  obtenerEspaciosPorParqueo(parqueoId: number): Observable<Respuesta<EspacioParqueo[]>> {
    return this.http.get<Respuesta<EspacioParqueo[]>>(`${this.espacioUrl}/parqueo/${parqueoId}`);
  }

  crearEspacio(espacio: EspacioParqueo): Observable<Respuesta<EspacioParqueo>> {
    return this.http.post<Respuesta<EspacioParqueo>>(this.espacioUrl, espacio);
  }

  eliminarEspacio(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.espacioUrl}/${id}`);
  }
}
