import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';
import { Preferences } from '@capacitor/preferences';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = 'http://localhost:5000/api/Auth';
  public isAuthenticated$ = new BehaviorSubject<boolean>(false);

  constructor(private http: HttpClient) {
    this.checkAuth();
  }

  async checkAuth() {
    const { value } = await Preferences.get({ key: 'auth_token' });
    this.isAuthenticated$.next(!!value);
  }

  login(usuario: string, password: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login`, { usuario, password }).pipe(
      tap(async (res) => {
        if (res && res.exito && res.datos) {
          await Preferences.set({ key: 'auth_token', value: res.datos.token });
          await Preferences.set({ key: 'user_info', value: JSON.stringify(res.datos) });
          this.isAuthenticated$.next(true);
        }
      })
    );
  }

  async logout() {
    await Preferences.remove({ key: 'auth_token' });
    await Preferences.remove({ key: 'user_info' });
    this.isAuthenticated$.next(false);
  }

  async getToken(): Promise<string | null> {
    const { value } = await Preferences.get({ key: 'auth_token' });
    return value;
  }
}
