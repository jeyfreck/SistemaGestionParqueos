import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ParqueoService } from '../../services/parqueo.service';
import { Parqueo } from '../../models/parqueo.model';
import { EspacioParqueo } from '../../models/espacio-parqueo.model';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-parqueos',
  templateUrl: './parqueos.page.html',
  styleUrls: ['./parqueos.page.scss'],
  standalone: false
})
export class ParqueosPage implements OnInit {
  parqueos: Parqueo[] = [];
  espacios: EspacioParqueo[] = [];
  cargando = true;
  segmenteSeleccionado = 'parqueos';

  // Modal Parqueo
  isParqueoModalOpen = false;
  parqueoForm!: FormGroup;
  modoEdicionParqueo = false;
  parqueoSeleccionadoId?: number;

  // Modal Espacio
  isEspacioModalOpen = false;
  espacioForm!: FormGroup;

  private Toast = Swal.mixin({
    toast: true,
    position: 'top-end',
    showConfirmButton: false,
    timer: 3000,
    timerProgressBar: true
  });

  constructor(
    private parqueoService: ParqueoService,
    private fb: FormBuilder
  ) {}

  ngOnInit() {
    this.initForms();
    this.cargarDatos();
  }

  initForms() {
    this.parqueoForm = this.fb.group({
      nombreParqueo: ['', [Validators.required, Validators.maxLength(150)]],
      direccion: ['', [Validators.required, Validators.maxLength(250)]],
      telefono: ['', [Validators.maxLength(25)]],
      capacidadTotal: [10, [Validators.required, Validators.min(1)]],
      activo: [true]
    });

    this.espacioForm = this.fb.group({
      parqueoId: ['', [Validators.required]],
      numeroEspacio: ['', [Validators.required, Validators.maxLength(20)]],
      disponible: [true],
      activo: [true]
    });
  }

  cargarDatos(event?: any) {
    this.cargando = true;
    this.parqueoService.obtenerTodos().subscribe({
      next: (res) => {
        this.parqueos = res.datos || [];
        this.parqueoService.obtenerEspacios().subscribe({
          next: (resEspacios) => {
            this.espacios = resEspacios.datos || [];
            this.cargando = false;
            if (event) event.target.complete();
          }
        });
      },
      error: () => {
        this.cargando = false;
        if (event) event.target.complete();
        this.Toast.fire({ icon: 'error', title: 'No se pudieron cargar los datos de parqueos' });
      }
    });
  }

  abrirModalNuevoParqueo() {
    this.modoEdicionParqueo = false;
    this.parqueoSeleccionadoId = undefined;
    this.parqueoForm.reset({ capacidadTotal: 10, activo: true });
    this.isParqueoModalOpen = true;
  }

  abrirModalEditarParqueo(p: Parqueo) {
    this.modoEdicionParqueo = true;
    this.parqueoSeleccionadoId = p.parqueoId;
    this.parqueoForm.patchValue({
      nombreParqueo: p.nombreParqueo,
      direccion: p.direccion,
      telefono: p.telefono,
      capacidadTotal: p.capacidadTotal,
      activo: p.activo
    });
    this.isParqueoModalOpen = true;
  }

  cerrarModalParqueo() {
    this.isParqueoModalOpen = false;
  }

  guardarParqueo() {
    if (this.parqueoForm.invalid) {
      this.Toast.fire({ icon: 'warning', title: 'Ingrese nombre, dirección y capacidad mayor a cero' });
      return;
    }

    const data: Parqueo = {
      ...this.parqueoForm.value,
      parqueoId: this.parqueoSeleccionadoId
    };

    if (this.modoEdicionParqueo && this.parqueoSeleccionadoId) {
      this.parqueoService.actualizar(this.parqueoSeleccionadoId, data).subscribe({
        next: (res) => {
          this.cerrarModalParqueo();
          if (res && res.exito) {
            this.Toast.fire({ icon: 'success', title: res.mensaje || 'Parqueo actualizado' });
            this.cargarDatos();
          } else {
            this.Toast.fire({ icon: 'error', title: res.mensaje });
          }
        },
        error: (err) => {
          this.cerrarModalParqueo();
          this.Toast.fire({ icon: 'error', title: err.error?.mensaje || 'Error en el servidor' });
        }
      });
    } else {
      this.parqueoService.crear(data).subscribe({
        next: (res) => {
          this.cerrarModalParqueo();
          if (res && res.exito) {
            this.Toast.fire({ icon: 'success', title: res.mensaje || 'Parqueo creado' });
            this.cargarDatos();
          } else {
            this.Toast.fire({ icon: 'error', title: res.mensaje });
          }
        },
        error: (err) => {
          this.cerrarModalParqueo();
          this.Toast.fire({ icon: 'error', title: err.error?.mensaje || 'Error en el servidor' });
        }
      });
    }
  }

  abrirModalNuevoEspacio() {
    this.espacioForm.reset({ disponible: true, activo: true });
    if (this.parqueos.length > 0) {
      this.espacioForm.patchValue({ parqueoId: this.parqueos[0].parqueoId });
    }
    this.isEspacioModalOpen = true;
  }

  cerrarModalEspacio() {
    this.isEspacioModalOpen = false;
  }

  guardarEspacio() {
    if (this.espacioForm.invalid) {
      this.Toast.fire({ icon: 'warning', title: 'Ingrese el parqueo y número de espacio' });
      return;
    }

    const data: EspacioParqueo = this.espacioForm.value;
    this.parqueoService.crearEspacio(data).subscribe({
      next: (res) => {
        this.cerrarModalEspacio();
        if (res && res.exito) {
          this.Toast.fire({ icon: 'success', title: res.mensaje || 'Espacio creado' });
          this.cargarDatos();
        } else {
          this.Toast.fire({ icon: 'error', title: res.mensaje });
        }
      },
      error: (err) => {
        this.cerrarModalEspacio();
        this.Toast.fire({ icon: 'error', title: err.error?.mensaje || 'El espacio ya existe' });
      }
    });
  }

  eliminarEspacio(espacio: EspacioParqueo) {
    Swal.fire({
      title: '¿Eliminar espacio?',
      text: `¿Eliminar espacio ${espacio.numeroEspacio}?`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Sí, eliminar',
      cancelButtonText: 'Cancelar'
    }).then((res) => {
      if (res.isConfirmed && espacio.espacioId) {
        this.parqueoService.eliminarEspacio(espacio.espacioId).subscribe({
          next: (r) => {
            if (r && r.exito) {
              this.Toast.fire({ icon: 'success', title: r.mensaje });
              this.cargarDatos();
            }
          }
        });
      }
    });
  }
}
