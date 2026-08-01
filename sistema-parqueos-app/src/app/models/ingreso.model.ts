export interface IngresoVehiculo {
  ingresoId?: number;
  vehiculoId: number;
  placa?: string;
  marcaModelo?: string;
  nombreCliente?: string;
  espacioId: number;
  numeroEspacio?: string;
  nombreParqueo?: string;
  fechaIngreso?: string;
  fechaSalida?: string;
  estado?: string;
  horasCalculadas?: number;
  montoCalculado?: number;
}

export interface RegistrarIngreso {
  vehiculoId: number;
  espacioId: number;
}

export interface RegistrarSalida {
  ingresoId: number;
}
