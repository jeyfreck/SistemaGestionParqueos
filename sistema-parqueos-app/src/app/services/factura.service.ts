import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Factura } from '../models/factura.model';
import { Respuesta } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class FacturaService {
  private apiUrl = 'http://localhost:5000/api/Factura';

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Factura[]>> {
    return this.http.get<Respuesta<Factura[]>>(this.apiUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Factura>> {
    return this.http.get<Respuesta<Factura>>(`${this.apiUrl}/${id}`);
  }
}
