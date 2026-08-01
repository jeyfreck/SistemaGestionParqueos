export interface Factura {
  facturaId?: number;
  ingresoId: number;
  placa: string;
  nombreCliente: string;
  cedulaCliente: string;
  numeroEspacio: string;
  tipoVehiculo: string;
  fechaIngreso: string;
  fechaSalida: string;
  fechaFactura: string;
  horasCobradas: number;
  montoTotal: number;
}
