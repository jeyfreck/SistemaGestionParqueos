import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ClienteService } from '../../services/cliente.service';
import { Cliente } from '../../models/cliente.model';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-clientes',
  templateUrl: './clientes.page.html',
  styleUrls: ['./clientes.page.scss'],
  standalone: false
})
export class ClientesPage implements OnInit {
  clientes: Cliente[] = [];
  cargando = true;
  isModalOpen = false;
  clienteForm!: FormGroup;
  modoEdicion = false;
  clienteSeleccionadoId?: number;

  private Toast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 3000,
    timerProgressBar: true
  });

  constructor(
    private clienteService: ClienteService,
    private fb: FormBuilder
  ) {}

  ngOnInit() {
    this.initForm();
    this.cargarClientes();
  }

  initForm() {
    this.clienteForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.maxLength(100)]],
      apellidos: ['', [Validators.required, Validators.maxLength(150)]],
      cedula: ['', [Validators.required, Validators.maxLength(25)]],
      telefono: ['', [Validators.maxLength(25)]],
      correo: ['', [Validators.email, Validators.maxLength(254)]],
      activo: [true]
    });
  }

  cargarClientes(event?: any) {
    this.cargando = true;
    this.clienteService.obtenerTodos().subscribe({
      next: (res) => {
        this.cargando = false;
        if (event) event.target.complete();
        if (res && res.exito) {
          this.clientes = res.datos || [];
        }
      },
      error: () => {
        this.cargando = false;
        if (event) event.target.complete();
        this.Toast.fire({ icon: 'error', title: 'No se pudieron cargar los clientes' });
      }
    });
  }

  abrirModalNuevo() {
    this.modoEdicion = false;
    this.clienteSeleccionadoId = undefined;
    this.clienteForm.reset({ activo: true });
    this.isModalOpen = true;
  }

  abrirModalEditar(cliente: Cliente) {
    this.modoEdicion = true;
    this.clienteSeleccionadoId = cliente.clienteId;
    this.clienteForm.patchValue({
      nombre: cliente.nombre,
      apellidos: cliente.apellidos,
      cedula: cliente.cedula,
      telefono: cliente.telefono,
      correo: cliente.correo,
      activo: cliente.activo
    });
    this.isModalOpen = true;
  }

  cerrarModal() {
    this.isModalOpen = false;
  }

  guardarCliente() {
    if (this.clienteForm.invalid) {
      this.Toast.fire({ icon: 'warning', title: 'Revise los campos requeridos del formulario' });
      return;
    }

    const clienteData: Cliente = {
      ...this.clienteForm.value,
      clienteId: this.clienteSeleccionadoId
    };

    if (this.modoEdicion && this.clienteSeleccionadoId) {
      this.clienteService.actualizar(this.clienteSeleccionadoId, clienteData).subscribe({
        next: (res) => {
          this.cerrarModal();
          if (res && res.exito) {
            this.Toast.fire({ icon: 'success', title: res.mensaje || 'Cliente actualizado correctamente' });
            this.cargarClientes();
          } else {
            this.Toast.fire({ icon: 'error', title: res.mensaje || 'Error al actualizar cliente' });
          }
        },
        error: (err) => {
          this.cerrarModal();
          const msg = err.error?.mensaje || 'Error en el servidor';
          this.Toast.fire({ icon: 'error', title: msg });
        }
      });
    } else {
      this.clienteService.crear(clienteData).subscribe({
        next: (res) => {
          this.cerrarModal();
          if (res && res.exito) {
            this.Toast.fire({ icon: 'success', title: res.mensaje || 'Cliente registrado correctamente' });
            this.cargarClientes();
          } else {
            this.Toast.fire({ icon: 'error', title: res.mensaje || 'Error al crear cliente' });
          }
        },
        error: (err) => {
          this.cerrarModal();
          const msg = err.error?.mensaje || 'Error en el servidor';
          this.Toast.fire({ icon: 'error', title: msg });
        }
      });
    }
  }

  eliminarCliente(cliente: Cliente) {
    Swal.fire({
      title: '¿Eliminar cliente?',
      text: `¿Está seguro de eliminar a ${cliente.nombre} ${cliente.apellidos}?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Sí, eliminar',
      cancelButtonText: 'Cancelar'
    }).then((result) => {
      if (result.isConfirmed && cliente.clienteId) {
        this.clienteService.eliminar(cliente.clienteId).subscribe({
          next: (res) => {
            if (res && res.exito) {
              this.Toast.fire({ icon: 'success', title: res.mensaje });
              this.cargarClientes();
            } else {
              this.Toast.fire({ icon: 'error', title: res.mensaje });
            }
          }
        });
      }
    });
  }
}
