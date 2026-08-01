export interface Tarifa {
  tarifaId?: number;
  tipoVehiculoId: number;
  descripcionTipoVehiculo?: string;
  descripcion: string;
  montoHora: number;
  activo?: boolean;
}
