export interface Vehiculo {
  vehiculoId?: number;
  clienteId: number;
  nombreCliente?: string;
  tipoVehiculoId: number;
  descripcionTipoVehiculo?: string;
  placa: string;
  marca: string;
  modelo?: string;
  color?: string;
  activo?: boolean;
}

export interface TipoVehiculo {
  tipoVehiculoId?: number;
  descripcion: string;
  activo?: boolean;
}
