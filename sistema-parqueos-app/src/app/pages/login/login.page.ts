import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-login',
  templateUrl: './login.page.html',
  styleUrls: ['./login.page.scss'],
  standalone: false
})
export class LoginPage implements OnInit {
  loginForm!: FormGroup;
  cargando = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit() {
    this.loginForm = this.fb.group({
      usuario: ['admin', [Validators.required]],
      password: ['admin123', [Validators.required]]
    });
  }

  onLogin() {
    if (this.loginForm.invalid) {
      Swal.fire({
        icon: 'warning',
        title: 'Formulario Inválido',
        text: 'Por favor complete todos los campos requeridos.'
      });
      return;
    }

    this.cargando = true;
    const { usuario, password } = this.loginForm.value;

    this.authService.login(usuario, password).subscribe({
      next: (res) => {
        this.cargando = false;
        if (res && res.exito) {
          Swal.fire({
            icon: 'success',
            title: '¡Bienvenido!',
            text: res.mensaje || 'Sesión iniciada correctamente',
            timer: 1500,
            showConfirmButton: false
          });
          this.router.navigate(['/dashboard']);
        } else {
          Swal.fire({
            icon: 'error',
            title: 'Error de Autenticación',
            text: res.mensaje || 'Credenciales incorrectas'
          });
        }
      },
      error: (err) => {
        this.cargando = false;
        Swal.fire({
          icon: 'error',
          title: 'Error de Conexión',
          text: 'No se pudo conectar con el servidor de API'
        });
      }
    });
  }
}
