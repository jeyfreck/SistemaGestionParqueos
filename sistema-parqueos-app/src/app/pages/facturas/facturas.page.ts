import { Component, OnInit } from '@angular/core';
import { FacturaService } from '../../services/factura.service';
import { Factura } from '../../models/factura.model';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-facturas',
  templateUrl: './facturas.page.html',
  styleUrls: ['./facturas.page.scss'],
  standalone: false
})
export class FacturasPage implements OnInit {
  facturas: Factura[] = [];
  cargando = true;
  facturaSeleccionada?: Factura;
  isModalOpen = false;

  constructor(private facturaService: FacturaService) {}

  ngOnInit() {
    this.cargarFacturas();
  }

  ionViewWillEnter() {
    this.cargarFacturas();
  }

  cargarFacturas(event?: any) {
    this.cargando = true;
    this.facturaService.obtenerTodos().subscribe({
      next: (res) => {
        this.cargando = false;
        if (event) event.target.complete();
        if (res && res.exito) {
          this.facturas = res.datos || [];
        }
      },
      error: () => {
        this.cargando = false;
        if (event) event.target.complete();
        Swal.fire('Error', 'No se pudieron cargar las facturas.', 'error');
      }
    });
  }

  verDetalle(f: Factura) {
    this.facturaSeleccionada = f;
    this.isModalOpen = true;
  }

  cerrarModal() {
    this.isModalOpen = false;
  }
}
