import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { VehiculoService } from '../../services/vehiculo.service';
import { ClienteService } from '../../services/cliente.service';
import { Vehiculo, TipoVehiculo } from '../../models/vehiculo.model';
import { Cliente } from '../../models/cliente.model';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-vehiculos',
  templateUrl: './vehiculos.page.html',
  styleUrls: ['./vehiculos.page.scss'],
  standalone: false
})
export class VehiculosPage implements OnInit {
  vehiculos: Vehiculo[] = [];
  clientes: Cliente[] = [];
  tiposVehiculo: TipoVehiculo[] = [];
  cargando = true;
  isModalOpen = false;
  vehiculoForm!: FormGroup;
  modoEdicion = false;
  vehiculoSeleccionadoId?: number;

  private Toast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 3000,
    timerProgressBar: true
  });

  constructor(
    private vehiculoService: VehiculoService,
    private clienteService: ClienteService,
    private fb: FormBuilder
  ) {}

  ngOnInit() {
    this.initForm();
    this.cargarDatos();
  }

  initForm() {
    this.vehiculoForm = this.fb.group({
      clienteId: ['', [Validators.required]],
      tipoVehiculoId: ['', [Validators.required]],
      placa: ['', [Validators.required, Validators.maxLength(20)]],
      marca: ['', [Validators.required, Validators.maxLength(100)]],
      modelo: ['', [Validators.maxLength(100)]],
      color: ['', [Validators.maxLength(50)]],
      activo: [true]
    });
  }

  cargarDatos(event?: any) {
    this.cargando = true;
    this.vehiculoService.obtenerTodos().subscribe({
      next: (res) => {
        this.vehiculos = res.datos || [];
        this.cargarClientesYTipos(event);
      },
      error: () => {
        this.cargando = false;
        if (event) event.target.complete();
        this.Toast.fire({ icon: 'error', title: 'No se pudieron cargar los vehículos' });
      }
    });
  }

  cargarClientesYTipos(event?: any) {
    this.clienteService.obtenerTodos().subscribe({
      next: (res) => {
        this.clientes = res.datos || [];
        this.vehiculoService.obtenerTiposVehiculo().subscribe({
          next: (resTipos) => {
            this.tiposVehiculo = resTipos.datos || [];
            this.cargando = false;
            if (event) event.target.complete();
          }
        });
      }
    });
  }

  abrirModalNuevo() {
    this.modoEdicion = false;
    this.vehiculoSeleccionadoId = undefined;
    this.vehiculoForm.reset({ activo: true });
    this.isModalOpen = true;
  }

  abrirModalEditar(v: Vehiculo) {
    this.modoEdicion = true;
    this.vehiculoSeleccionadoId = v.vehiculoId;
    this.vehiculoForm.patchValue({
      clienteId: v.clienteId,
      tipoVehiculoId: v.tipoVehiculoId,
      placa: v.placa,
      marca: v.marca,
      modelo: v.modelo,
      color: v.color,
      activo: v.activo
    });
    this.isModalOpen = true;
  }

  cerrarModal() {
    this.isModalOpen = false;
  }

  guardarVehiculo() {
    if (this.vehiculoForm.invalid) {
      this.Toast.fire({ icon: 'warning', title: 'Seleccione cliente, tipo e ingrese placa y marca' });
      return;
    }

    const data: Vehiculo = {
      ...this.vehiculoForm.value,
      vehiculoId: this.vehiculoSeleccionadoId
    };

    if (this.modoEdicion && this.vehiculoSeleccionadoId) {
      this.vehiculoService.actualizar(this.vehiculoSeleccionadoId, data).subscribe({
        next: (res) => {
          this.cerrarModal();
          if (res && res.exito) {
            this.Toast.fire({ icon: 'success', title: res.mensaje || 'Vehículo actualizado' });
            this.cargarDatos();
          } else {
            this.Toast.fire({ icon: 'error', title: res.mensaje || 'Error al actualizar' });
          }
        },
        error: (err) => {
          this.cerrarModal();
          this.Toast.fire({ icon: 'error', title: err.error?.mensaje || 'Error en el servidor' });
        }
      });
    } else {
      this.vehiculoService.crear(data).subscribe({
        next: (res) => {
          this.cerrarModal();
          if (res && res.exito) {
            this.Toast.fire({ icon: 'success', title: res.mensaje || 'Vehículo creado' });
            this.cargarDatos();
          } else {
            this.Toast.fire({ icon: 'error', title: res.mensaje || 'Error al crear' });
          }
        },
        error: (err) => {
          this.cerrarModal();
          this.Toast.fire({ icon: 'error', title: err.error?.mensaje || 'Error en el servidor' });
        }
      });
    }
  }

  eliminarVehiculo(v: Vehiculo) {
    Swal.fire({
      title: '¿Eliminar vehículo?',
      text: `¿Eliminar vehículo con placa ${v.placa}?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Sí, eliminar',
      cancelButtonText: 'Cancelar'
    }).then((res) => {
      if (res.isConfirmed && v.vehiculoId) {
        this.vehiculoService.eliminar(v.vehiculoId).subscribe({
          next: (r) => {
            if (r && r.exito) {
              this.Toast.fire({ icon: 'success', title: r.mensaje });
              this.cargarDatos();
            } else {
              this.Toast.fire({ icon: 'error', title: r.mensaje });
            }
          }
        });
      }
    });
  }
}
