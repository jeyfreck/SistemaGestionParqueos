import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Cliente } from '../models/cliente.model';
import { Respuesta } from '../models/dashboard.model';

@Injectable({
  providedIn: 'root'
})
export class ClienteService {
  private apiUrl = 'http://localhost:5000/api/Cliente';

  constructor(private http: HttpClient) {}

  obtenerTodos(): Observable<Respuesta<Cliente[]>> {
    return this.http.get<Respuesta<Cliente[]>>(this.apiUrl);
  }

  obtenerPorId(id: number): Observable<Respuesta<Cliente>> {
    return this.http.get<Respuesta<Cliente>>(`${this.apiUrl}/${id}`);
  }

  crear(cliente: Cliente): Observable<Respuesta<Cliente>> {
    return this.http.post<Respuesta<Cliente>>(this.apiUrl, cliente);
  }

  actualizar(id: number, cliente: Cliente): Observable<Respuesta<boolean>> {
    return this.http.put<Respuesta<boolean>>(`${this.apiUrl}/${id}`, cliente);
  }

  eliminar(id: number): Observable<Respuesta<boolean>> {
    return this.http.delete<Respuesta<boolean>>(`${this.apiUrl}/${id}`);
  }
}
