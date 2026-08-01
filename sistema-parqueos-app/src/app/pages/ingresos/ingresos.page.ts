import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { IngresoService } from '../../services/ingreso.service';
import { VehiculoService } from '../../services/vehiculo.service';
import { ParqueoService } from '../../services/parqueo.service';
import { IngresoVehiculo, RegistrarIngreso, RegistrarSalida } from '../../models/ingreso.model';
import { Vehiculo } from '../../models/vehiculo.model';
import { EspacioParqueo } from '../../models/espacio-parqueo.model';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-ingresos',
  templateUrl: './ingresos.page.html',
  styleUrls: ['./ingresos.page.scss'],
  standalone: false
})
export class IngresosPage implements OnInit {
  ingresos: IngresoVehiculo[] = [];
  vehiculos: Vehiculo[] = [];
  espaciosDisponibles: EspacioParqueo[] = [];
  cargando = true;
  isModalOpen = false;
  ingresoForm!: FormGroup;

  private Toast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 3000,
    timerProgressBar: true
  });

  constructor(
    private ingresoService: IngresoService,
    private vehiculoService: VehiculoService,
    private parqueoService: ParqueoService,
    private fb: FormBuilder
  ) {}

  ngOnInit() {
    this.initForm();
    this.cargarDatos();
  }

  initForm() {
    this.ingresoForm = this.fb.group({
      vehiculoId: ['', [Validators.required]],
      espacioId: ['', [Validators.required]]
    });
  }

  cargarDatos(event?: any) {
    this.cargando = true;
    this.ingresoService.obtenerTodos().subscribe({
      next: (res) => {
        this.ingresos = res.datos || [];
        this.cargarAuxiliares(event);
      },
      error: () => {
        this.cargando = false;
        if (event) event.target.complete();
        this.Toast.fire({ icon: 'error', title: 'No se pudieron cargar los registros de ingresos' });
      }
    });
  }

  cargarAuxiliares(event?: any) {
    this.vehiculoService.obtenerTodos().subscribe({
      next: (resVeh) => {
        this.vehiculos = resVeh.datos || [];
        this.parqueoService.obtenerEspacios().subscribe({
          next: (resEsp) => {
            const todos = resEsp.datos || [];
            this.espaciosDisponibles = todos.filter(e => e.disponible && e.activo);
            this.cargando = false;
            if (event) event.target.complete();
          }
        });
      }
    });
  }

  abrirModalNuevoIngreso() {
    if (this.espaciosDisponibles.length === 0) {
      this.Toast.fire({ icon: 'warning', title: 'En este momento no hay espacios libres' });
      return;
    }
    this.ingresoForm.reset();
    this.isModalOpen = true;
  }

  cerrarModal() {
    this.isModalOpen = false;
  }

  guardarIngreso() {
    if (this.ingresoForm.invalid) {
      this.Toast.fire({ icon: 'warning', title: 'Seleccione el vehículo y el espacio de parqueo' });
      return;
    }

    const dto: RegistrarIngreso = this.ingresoForm.value;

    this.ingresoService.registrarIngreso(dto).subscribe({
      next: (res) => {
        this.cerrarModal();
        if (res && res.exito) {
          this.Toast.fire({ icon: 'success', title: res.mensaje || 'Ingreso registrado correctamente' });
          this.cargarDatos();
        } else {
          this.Toast.fire({ icon: 'error', title: res.mensaje || 'Imposible registrar ingreso' });
        }
      },
      error: (err) => {
        this.cerrarModal();
        this.Toast.fire({ icon: 'error', title: err.error?.mensaje || 'Error en el servidor' });
      }
    });
  }

  registrarSalida(ingreso: IngresoVehiculo) {
    if (!ingreso.ingresoId) return;

    Swal.fire({
      title: '¿Registrar Salida y Generar Factura?',
      html: `Vehículo: <strong>${ingreso.placa}</strong><br>Espacio: <strong>${ingreso.numeroEspacio}</strong>`,
      icon: 'question',
      showCancelButton: true,
      confirmButtonText: 'Sí, Facturar Salida',
      cancelButtonText: 'Cancelar',
      confirmButtonColor: '#10b981'
    }).then((result) => {
      if (result.isConfirmed) {
        const dto: RegistrarSalida = { ingresoId: ingreso.ingresoId! };

        this.ingresoService.registrarSalida(dto).subscribe({
          next: (res) => {
            if (res && res.exito && res.datos) {
              const f = res.datos;
              Swal.fire({
                icon: 'success',
                title: '¡Factura Generada!',
                html: `
                  <div style="text-align: left; font-size: 14px; background: #f8fafc; padding: 12px; border-radius: 8px;">
                    <p><strong>N° Factura:</strong> #${f.facturaId}</p>
                    <p><strong>Cliente:</strong> ${f.nombreCliente}</p>
                    <p><strong>Placa:</strong> ${f.placa}</p>
                    <p><strong>Horas cobradas:</strong> ${f.horasCobradas} hrs</p>
                    <hr>
                    <h3 style="color: #059669; margin: 0;">Monto Total: ₡${f.montoTotal.toLocaleString('es-CR')}</h3>
                  </div>
                `,
                confirmButtonText: 'Aceptar'
              });
              this.cargarDatos();
            } else {
              this.Toast.fire({ icon: 'error', title: res.mensaje || 'Error al procesar salida' });
            }
          },
          error: (err) => {
            this.Toast.fire({ icon: 'error', title: err.error?.mensaje || 'Error al procesar salida' });
          }
        });
      }
    });
  }
}
